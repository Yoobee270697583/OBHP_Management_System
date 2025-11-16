using OBHP_Management_System.Commands;
using OBHP_Management_System.Services;
using OBHP_Management_System.ViewModels.Base;
using OBHP_Management_System.Views;
using System.Windows;
using System.Windows.Input;

namespace OBHP_Management_System.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly DatabaseService _databaseService;

        // ==================== CONSTRUCTOR ====================
        public MainWindowViewModel()
        {
            _databaseService = ServiceLocator.Instance.GetService<DatabaseService>();
            InitializeCommands();
        }

        // ==================== COMMANDS ====================
        public ICommand LoginAsAdminCommand { get; private set; } = null!;
        public ICommand LoginAsVisitorCommand { get; private set; } = null!;
        public ICommand RegisterNewVisitorCommand { get; private set; } = null!;

        // ==================== METHODS ====================
        private void InitializeCommands()
        {
            LoginAsAdminCommand = new RelayCommand(
                executeMethod: _ => NavigateToAdminLogin(),
                CanExecuteMethod: _ => true
            );
            LoginAsVisitorCommand = new RelayCommand(
                executeMethod: _ => NavigateToVisitorLogin(),
                CanExecuteMethod: _ => true
            );
            RegisterNewVisitorCommand = new RelayCommand(
                executeMethod: _ => NavigateToNewVisitor(),
                CanExecuteMethod: _ => true
            );
        }

        private void NavigateToAdminLogin()
        {
            var adminLoginWindow = new AdminLoginView
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            adminLoginWindow.Show();

            CloseCurrentWindow();
        }
        private void NavigateToVisitorLogin()
        {
            var visitorLoginWindow = new VisitorLoginView
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            visitorLoginWindow.Show();

            CloseCurrentWindow();
        }
        private void NavigateToNewVisitor()
        {
            var newVisitorView = new NewVisitorView
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            newVisitorView.Show();
            CloseCurrentWindow();
        }
        private void CloseCurrentWindow()
        {
            // Find and close the window that owns this view model
            Application.Current.Windows
                .OfType<MainWindow>()
                .FirstOrDefault(w => w.DataContext == this)
                ?.Close();
        }
    }
}
