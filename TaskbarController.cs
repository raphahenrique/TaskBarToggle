using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Diagnostics;

namespace TaskbarToggle;

public static class TaskbarController
{
    private const string RegistryKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StuckRects3";
    private const string RegistryValueName = "Settings";
    private const int AutoHideByteIndex = 8;
    private const byte AutoHideEnabled = 0x03;
    private const byte AutoHideDisabled = 0x02;

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, string lParam);
    
    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr FindWindow(string? lpClassName, string? lpWindowName);
    
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);
    
    [DllImport("shell32.dll", SetLastError = true)]
    private static extern void SHChangeNotify(int wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);

    private static readonly IntPtr HWND_BROADCAST = new IntPtr(0xffff);
    private const uint WM_SETTINGCHANGE = 0x001A;
    private const uint WM_USER = 0x0400;
    private const uint WM_COMMAND = 0x0111;
    private const int APPBAR_STATE_AUTOHIDE = 0x01;
    private const int APPBAR_STATE_ALWAYSONTOP = 0x02;
    private const int SHCNE_ASSOCCHANGED = 0x08000000;
    private const uint SHCNF_IDLIST = 0x0000;
    
    // Configuração: true = reinicia Explorer (mais garantido), false = tenta apenas refresh
    public static bool ForceExplorerRestart { get; set; } = true;

    /// <summary>
    /// Verifica se o auto-hide da taskbar está ativado
    /// </summary>
    public static bool IsAutoHideEnabled()
    {
        try
        {
            Console.WriteLine($"[DEBUG] IsAutoHideEnabled - Abrindo chave: {RegistryKeyPath}");
            using var key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath);
            if (key == null)
            {
                Console.WriteLine("[ERROR] Chave do registro não encontrada!");
                return false;
            }

            var settings = key.GetValue(RegistryValueName) as byte[];
            if (settings == null || settings.Length <= AutoHideByteIndex)
            {
                Console.WriteLine("[ERROR] Settings inválido ou muito curto");
                return false;
            }

            bool isEnabled = settings[AutoHideByteIndex] == AutoHideEnabled;
            Console.WriteLine($"[DEBUG] IsAutoHideEnabled - Byte[{AutoHideByteIndex}] = 0x{settings[AutoHideByteIndex]:X2}, Result: {isEnabled}");
            return isEnabled;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] IsAutoHideEnabled exception: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Alterna o estado do auto-hide da taskbar
    /// </summary>
    public static bool ToggleAutoHide()
    {
        try
        {
            Console.WriteLine($"[DEBUG] ToggleAutoHide - Abrindo chave para escrita: {RegistryKeyPath}");
            using var key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath, writable: true);
            if (key == null)
            {
                Console.WriteLine("[ERROR] Não foi possível abrir chave para escrita!");
                return false;
            }

            var settings = key.GetValue(RegistryValueName) as byte[];
            if (settings == null || settings.Length <= AutoHideByteIndex)
            {
                Console.WriteLine("[ERROR] Settings inválido");
                return false;
            }

            // Alterna entre os estados
            bool currentlyHidden = settings[AutoHideByteIndex] == AutoHideEnabled;
            byte newValue = currentlyHidden ? AutoHideDisabled : AutoHideEnabled;
            Console.WriteLine($"[DEBUG] Alterando byte[{AutoHideByteIndex}] de 0x{settings[AutoHideByteIndex]:X2} para 0x{newValue:X2}");
            settings[AutoHideByteIndex] = newValue;

            // Grava no registro
            Console.WriteLine("[DEBUG] Gravando no registro...");
            key.SetValue(RegistryValueName, settings, RegistryValueKind.Binary);

            // Notifica o Windows Explorer para aplicar as mudanças
            Console.WriteLine("[DEBUG] Notificando o Explorer...");
            
            // Múltiplas mensagens para garantir que o Windows aplique a mudança
            SendMessage(HWND_BROADCAST, WM_SETTINGCHANGE, IntPtr.Zero, "TraySettings");
            SendMessage(HWND_BROADCAST, WM_SETTINGCHANGE, IntPtr.Zero, "ShellTrayWnd");
            
            // Força o Explorer a recarregar as configurações da taskbar
            RefreshTaskbar();

            Console.WriteLine("[DEBUG] ToggleAutoHide - Sucesso!");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] ToggleAutoHide exception: {ex.Message}");
            Console.WriteLine($"[ERROR] Stack trace: {ex.StackTrace}");
            return false;
        }
    }

    /// <summary>
    /// Define o estado do auto-hide explicitamente
    /// </summary>
    public static bool SetAutoHide(bool enable)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath, writable: true);
            if (key == null)
                return false;

            var settings = key.GetValue(RegistryValueName) as byte[];
            if (settings == null || settings.Length <= AutoHideByteIndex)
                return false;

            settings[AutoHideByteIndex] = enable ? AutoHideEnabled : AutoHideDisabled;

            key.SetValue(RegistryValueName, settings, RegistryValueKind.Binary);

            SendMessage(HWND_BROADCAST, WM_SETTINGCHANGE, IntPtr.Zero, "TraySettings");

            return true;
        }
        catch
        {
            return false;
        }
    }
    
    /// <summary>
    /// Força o refresh da taskbar para aplicar as mudanças
    /// </summary>
    private static void RefreshTaskbar()
    {
        try
        {
            Console.WriteLine("[DEBUG] RefreshTaskbar - Procurando janela da taskbar...");
            
            // Se configurado para forçar restart do Explorer, faz direto
            if (ForceExplorerRestart)
            {
                Console.WriteLine("[DEBUG] Modo ForceExplorerRestart ativado");
                RestartExplorer();
                return;
            }
            
            // Tenta primeiro o método suave
            IntPtr taskbarHandle = FindWindow("Shell_TrayWnd", null);
            
            if (taskbarHandle != IntPtr.Zero)
            {
                Console.WriteLine("[DEBUG] Taskbar encontrada, enviando mensagens...");
                
                // Envia mensagens para a taskbar atualizar
                PostMessage(taskbarHandle, WM_SETTINGCHANGE, IntPtr.Zero, IntPtr.Zero);
                
                // Pequeno delay para garantir processamento
                System.Threading.Thread.Sleep(50);
                
                Console.WriteLine("[DEBUG] RefreshTaskbar concluído");
            }
            else
            {
                Console.WriteLine("[WARN] Janela da taskbar não encontrada, reiniciando Explorer...");
                RestartExplorer();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] RefreshTaskbar: {ex.Message}");
        }
    }
    
    /// <summary>
    /// Reinicia o Windows Explorer (método mais garantido mas causa um flash na tela)
    /// </summary>
    private static void RestartExplorer()
    {
        try
        {
            Console.WriteLine("[DEBUG] Reiniciando Explorer...");
            
            // Salva a janela ativa atual
            IntPtr foregroundWindow = GetForegroundWindow();
            
            // Mata todos os processos Explorer
            foreach (var process in Process.GetProcessesByName("explorer"))
            {
                process.Kill();
                process.WaitForExit();
            }
            
            // Aguarda um pouco
            System.Threading.Thread.Sleep(500);
            
            // Inicia o Explorer usando API do Windows para evitar abrir janela
            RunExplorerSilent();
            
            // Aguarda o Explorer inicializar
            System.Threading.Thread.Sleep(1000);
            
            // Fecha qualquer janela do Explorer que tenha aberto
            CloseExplorerWindows();
            
            // Restaura o foco para a janela anterior (nosso app na tray)
            if (foregroundWindow != IntPtr.Zero)
            {
                SetForegroundWindow(foregroundWindow);
            }
            
            Console.WriteLine("[DEBUG] Explorer reiniciado");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] RestartExplorer: {ex.Message}");
        }
    }
    
    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();
    
    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);
    
    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
    
    [DllImport("user32.dll")]
    private static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string? lpszWindow);
    
    private const int SW_HIDE = 0;
    
    /// <summary>
    /// Inicia o Explorer de forma silenciosa
    /// </summary>
    private static void RunExplorerSilent()
    {
        try
        {
            // Usa API do shell para reiniciar o Explorer sem abrir janelas
            var psi = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c start /b explorer.exe",
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };
            
            var process = Process.Start(psi);
            process?.WaitForExit();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] RunExplorerSilent: {ex.Message}");
            // Fallback
            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                UseShellExecute = true
            });
        }
    }
    
    /// <summary>
    /// Fecha todas as janelas abertas do Explorer
    /// </summary>
    private static void CloseExplorerWindows()
    {
        try
        {
            Console.WriteLine("[DEBUG] Fechando janelas do Explorer...");
            
            // Procura por janelas do Explorer (CabinetWClass é a classe das janelas do Explorer)
            IntPtr hwnd = IntPtr.Zero;
            int count = 0;
            
            while ((hwnd = FindWindow("CabinetWClass", null)) != IntPtr.Zero && count < 10)
            {
                Console.WriteLine($"[DEBUG] Fechando janela do Explorer: {hwnd}");
                PostMessage(hwnd, 0x0010, IntPtr.Zero, IntPtr.Zero); // WM_CLOSE
                count++;
                System.Threading.Thread.Sleep(50);
            }
            
            Console.WriteLine($"[DEBUG] Fechadas {count} janelas");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] CloseExplorerWindows: {ex.Message}");
        }
    }
}
