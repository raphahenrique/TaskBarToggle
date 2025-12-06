using System.Windows.Forms;
using TaskbarToggle;

// Configura a aplicação para usar estilos visuais do Windows
Application.EnableVisualStyles();
Application.SetCompatibleTextRenderingDefault(false);

// Cria e inicia o gerenciador da system tray com ApplicationContext
Application.Run(new TrayManager());
