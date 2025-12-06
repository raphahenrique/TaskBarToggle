using System.Drawing;
using System.Windows.Forms;

namespace TaskbarToggle;

public class TrayManager : ApplicationContext
{
    private readonly NotifyIcon _notifyIcon;
    private readonly ContextMenuStrip _contextMenu;
    private readonly string _iconShowPath;
    private readonly string _iconHidePath;
    private bool _isToggling = false;

    public TrayManager()
    {
        Console.WriteLine("[DEBUG] Iniciando TrayManager...");
        
        // Caminhos dos ícones
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        _iconShowPath = Path.Combine(baseDir, "icon_show.ico");
        _iconHidePath = Path.Combine(baseDir, "icon_hide.ico");
        
        Console.WriteLine($"[DEBUG] Ícones: {_iconShowPath}");

        // Cria o menu de contexto
        _contextMenu = new ContextMenuStrip();
        
        var toggleMenuItem = new ToolStripMenuItem("Alternar Auto-Hide");
        toggleMenuItem.Click += OnToggleAutoHide;
        _contextMenu.Items.Add(toggleMenuItem);
        
        _contextMenu.Items.Add(new ToolStripSeparator());
        
        var exitMenuItem = new ToolStripMenuItem("Sair");
        exitMenuItem.Click += OnExit;
        _contextMenu.Items.Add(exitMenuItem);

        // Cria o ícone da bandeja
        _notifyIcon = new NotifyIcon
        {
            ContextMenuStrip = _contextMenu,
            Visible = true,
            Text = "Taskbar Toggle"
        };

        // Usa DoubleClick ao invés de Click para evitar conflitos com o menu de contexto
        _notifyIcon.DoubleClick += OnTrayIconDoubleClick;

        // Define o ícone inicial baseado no estado atual
        UpdateIcon();
    }

    private void OnTrayIconDoubleClick(object? sender, EventArgs e)
    {
        // Double-click alterna o auto-hide
        ToggleAutoHide();
    }

    private void OnToggleAutoHide(object? sender, EventArgs e)
    {
        ToggleAutoHide();
    }

    private async void ToggleAutoHide()
    {
        if (_isToggling)
        {
            Console.WriteLine("[DEBUG] Já está alternando, ignorando clique...");
            return;
        }
        
        _isToggling = true;
        Console.WriteLine("[DEBUG] ToggleAutoHide - Iniciando...");
        
        try
        {
            // Executa em thread separada para não bloquear a UI
            bool success = await Task.Run(() => TaskbarController.ToggleAutoHide());
            
            Console.WriteLine($"[DEBUG] ToggleAutoHide - Resultado: {success}");
            
            if (success)
            {
                // Pequeno delay para o Windows processar a mudança
                await Task.Delay(200);
                
                UpdateIcon();
                
                // Mostra um balão notificando o usuário
                string state = TaskbarController.IsAutoHideEnabled() ? "ativado" : "desativado";
                _notifyIcon.ShowBalloonTip(
                    2000,
                    "Taskbar Toggle",
                    $"Auto-hide {state}",
                    ToolTipIcon.Info
                );
            }
            else
            {
                Console.WriteLine("[ERROR] Falha ao alternar auto-hide");
                _notifyIcon.ShowBalloonTip(
                    3000,
                    "Taskbar Toggle",
                    "Erro ao alterar configuração da taskbar",
                    ToolTipIcon.Error
                );
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] ToggleAutoHide exception: {ex.Message}");
            Console.WriteLine($"[ERROR] Stack trace: {ex.StackTrace}");
        }
        finally
        {
            _isToggling = false;
            Console.WriteLine("[DEBUG] ToggleAutoHide - Finalizado");
        }
    }

    private void UpdateIcon()
    {
        try
        {
            Console.WriteLine("[DEBUG] UpdateIcon - Iniciando...");
            bool isAutoHideEnabled = TaskbarController.IsAutoHideEnabled();
            Console.WriteLine($"[DEBUG] Auto-hide enabled: {isAutoHideEnabled}");
            string iconPath = isAutoHideEnabled ? _iconHidePath : _iconShowPath;
            if (File.Exists(iconPath))
            {
                Console.WriteLine($"[DEBUG] Carregando ícone: {iconPath}");
                
                // Libera ícone anterior se existir
                var oldIcon = _notifyIcon.Icon;
                _notifyIcon.Icon = new Icon(iconPath);
                if (oldIcon != null && oldIcon != SystemIcons.Application)
                {
                    oldIcon.Dispose();
                }
            }
            else
            {
                Console.WriteLine($"[WARN] Ícone não encontrado: {iconPath}");
                _notifyIcon.Icon = SystemIcons.Application;
            }

            // Atualiza o texto do tooltip
            string state = isAutoHideEnabled ? "oculta automaticamente" : "sempre visível";
            _notifyIcon.Text = $"Taskbar Toggle - {state}";
            Console.WriteLine($"[DEBUG] UpdateIcon - Concluído: {state}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] UpdateIcon: {ex.Message}");
            _notifyIcon.Icon = SystemIcons.Application;
        }
    }

    private void OnExit(object? sender, EventArgs e)
    {
        _notifyIcon.Visible = false;
        ExitThread();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _notifyIcon?.Dispose();
            _contextMenu?.Dispose();
        }
        base.Dispose(disposing);
    }
}
