using OBHP_Management_System.Commands;
using OBHP_Management_System.Services;
using OBHP_Management_System.Views;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace OBHP_Management_System.ViewModels
{
    public class AdminLoginViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        // ==================== FIELDS ====================
        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isLoading = false;

        // ==================== PROPERTIES ====================
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged();
                (LoginCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
                (LoginCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
                (LoginCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        // ==================== COMMANDS ====================
        public ICommand LoginCommand { get; set; }
        public ICommand BackToMainCommand { get; set; }

        // ==================== CONSTRUCTOR ====================
        public AdminLoginViewModel()
        {
            InitializeCommands();
        }

        // ==================== METHODS ====================
        private void InitializeCommands()
        {
            LoginCommand = new RelayCommand(
                executeMethod: (param) => Login(),
                CanExecuteMethod: (param) => CanLogin()
            );

            BackToMainCommand = new RelayCommand(
                executeMethod: (param) => GoBackToMain(),
                CanExecuteMethod: (param) => true
            );
        }

        private async void Login()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                // Validate input
                if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "Please enter both username and password.";
                    return;
                }

                // Use your SampleDataService for authentication
                var admin = SampleDataService.ValidateAdminLogin(Username, Password);

                if (admin != null)
                {
                    // Login successful - open admin dashboard
                    var dashboardWindow = new Window
                    {
                        Title = "Admin Dashboard - OBHP Management System",
                        Width = 1200,
                        Height = 800,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen,
                        Content = new AdminDashView()
                    };

                    dashboardWindow.Show();

                    // Close login window
                    Application.Current.Windows
                        .OfType<Window>()
                        .FirstOrDefault(w => w.DataContext == this)?.Close();
                }
                else
                {
                    ErrorMessage = "Invalid username or password.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Login failed: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void GoBackToMain()
        {
            // Navigate back to main login selection window
            var mainWindow = new MainWindow();
            mainWindow.Show();

            // Close current admin login window
            Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.DataContext == this)?.Close();
        }

        private bool CanLogin()
        {
            return !IsLoading &&
                   !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Password);
        }
    }
}
