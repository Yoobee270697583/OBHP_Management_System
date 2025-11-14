using OBHP_Management_System.Commands;
using OBHP_Management_System.Views;
using System.Windows;
using System.Windows.Input;

namespace OBHP_Management_System.ViewModels
{
    public class MainWindowViewModel
    {
        // ==================== COMMANDS ====================
        public ICommand LoginAsAdminCommand { get; set; }
        public ICommand LoginAsVisitorCommand { get; set; }

        // ==================== CONSTRUCTOR ====================
        public MainWindowViewModel()
        {
            InitializeCommands();
        }

        // ==================== METHODS ====================
        private void InitializeCommands()
        {
            LoginAsAdminCommand = new RelayCommand(
                executeMethod: (param) => AdminLogin(param),
                CanExecuteMethod: (param) => true
            );
            LoginAsVisitorCommand = new RelayCommand(
                executeMethod: (param) => VisitorLogin(param),
                CanExecuteMethod: (param) => true
            );
        }
        private void VisitorLogin(object param)
        {
            var currentWindow = param as Window;

            var visitorLoginWindow = new VisitorLoginView
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            visitorLoginWindow.Show();

            currentWindow?.Close();
        }
        private void AdminLogin(object param)
        {
            var currentWindow = param as Window;

            var adminLoginWindow = new AdminLoginView
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            adminLoginWindow.Show();

            currentWindow?.Close();
        }
    }
}
