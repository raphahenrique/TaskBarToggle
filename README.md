# TaskBar Toggle - Utilitário para Windows 11

![Windows 11](https://img.shields.io/badge/Windows-11-blue)
![.NET 8](https://img.shields.io/badge/.NET-8.0-purple)
![License](https://img.shields.io/badge/license-MIT-green)

Aplicativo leve para alternar rapidamente o auto-hide da barra de tarefas do Windows 11.

## 🎯 Funcionalidades

- **Ícone na System Tray**: Fica discretamente na bandeja do sistema
- **Alternância Rápida**: Clique esquerdo ou menu de contexto para alternar
- **Notificações**: Balão informativo ao alternar o estado
- **Integração Nativa**: Usa as mesmas configurações do Windows (registro)

## 🚀 Como Usar

### Compilar

```powershell
dotnet build -c Release
```

### Executar

```powershell
dotnet run
```

Ou execute o arquivo compilado:
```powershell
.\bin\Debug\net8.0-windows\TaskBarToggle.exe
```

### Utilização

1. O aplicativo inicia minimizado na system tray (bandeja do sistema)
2. **Clique esquerdo** no ícone: alterna o auto-hide da taskbar
3. **Clique direito** no ícone: abre menu com opções
   - "Alternar Auto-Hide"
   - "Sair"
4. O ícone muda automaticamente conforme o estado:
   - Azul = taskbar visível
   - Laranja = taskbar oculta

## 📁 Estrutura do Projeto

```
TaskBarToggle/
├── Program.cs              # Entry point da aplicação
├── TrayManager.cs          # Gerencia o ícone e menu da system tray
├── TaskbarController.cs    # Controla a configuração da taskbar via registro
├── TaskBarToggle.csproj    # Arquivo do projeto
├── icon_show.ico           # Ícone para taskbar visível
├── icon_hide.ico           # Ícone para taskbar oculta
└── create_icons.ps1        # Script para recriar os ícones
```

## ⚙️ Tecnologias

- **.NET 8.0** - Framework
- **Windows Forms** - Para NotifyIcon e system tray
- **Windows Registry API** - Para manipular configurações da taskbar
- **Win32 API** - Para notificar o Windows sobre mudanças

## 🔧 Como Funciona

O aplicativo manipula diretamente a chave de registro usada pelo Windows:

```
HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\StuckRects3
```

No valor binário `Settings`, o **byte 8** controla o auto-hide:
- `0x02` = Taskbar sempre visível
- `0x03` = Auto-hide ativado

Após modificar o registro, o aplicativo envia a mensagem `WM_SETTINGCHANGE` para o Windows Explorer recarregar as configurações.

## 📝 Recriar os Ícones

Se precisar recriar os ícones:

```powershell
powershell -ExecutionPolicy Bypass -File create_icons.ps1
```

## 🎨 Personalização

Você pode substituir os arquivos `icon_show.ico` e `icon_hide.ico` por ícones personalizados (32x32 pixels recomendado).

## ⚠️ Requisitos

- Windows 11 (ou Windows 10)
- .NET 8.0 SDK ou Runtime
- Permissões para modificar o registro do usuário atual

## 📦 Distribuição

Para criar um executável standalone:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

O executável estará em: `bin\Release\net8.0-windows\win-x64\publish\`

## 🚀 Iniciar com o Windows (Opcional)

Para iniciar automaticamente com o Windows:

1. Pressione `Win + R`
2. Digite: `shell:startup`
3. Copie o atalho do `TaskBarToggle.exe` para esta pasta

---

**Desenvolvido com C# e .NET 8** | Windows 11
