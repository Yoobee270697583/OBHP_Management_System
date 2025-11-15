using OBHP_Management_System.Commands;
using OBHP_Management_System.Services;
using OBHP_Management_System.ViewModels.Base;
using OBHP_Management_System.Views;
using System.Windows;
using System.Windows.Input;

namespace OBHP_Management_System.ViewModels
{
    public class AdminLoginViewModel : ViewModelBase
    {
        private readonly DatabaseService _databaseService;
        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isLoading = false;

        // ==================== CONSTRUCTOR ====================
        public AdminLoginViewModel()
        {
            _databaseService = ServiceLocator.Instance.GetService<DatabaseService>();
            InitializeCommands();
        }

        // ==================== PROPERTIES ====================
        public string Username
        {
            get => _username;
            set
            {
                SetProperty(ref _username, value);
                (LoginCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                SetProperty(ref _password, value);
                (LoginCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                SetProperty(ref _isLoading, value);
                (LoginCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        // ==================== COMMANDS ====================
        public ICommand LoginCommand { get; private set; }
        public ICommand BackToMainCommand { get; private set; }


        // ==================== METHODS ====================
        private void InitializeCommands()
        {
            LoginCommand = new RelayCommand(
                executeMethod: async _ => await LoginAsync(),
                CanExecuteMethod: _ => CanLogin()
            );

            BackToMainCommand = new RelayCommand(
                executeMethod: _ => GoBackToMain(),
                CanExecuteMethod: _ => true
            );
        }

        private async Task LoginAsync()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "Please enter both username and password.";
                    return;
                }

                // Use repository pattern instead of SampleDataService
                var admin = await _databaseService.Admins.ValidateLoginAsync(Username, Password);

                if (admin != null)
                {
                    // Login successful - open admin dashboard
                    var dashboardWindow = new Window
                    {
                        Title = "Admin Dashboard - OBHP Management System",
                        Width = 1200,
                        Height = 800,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen,
                        Content = new AdminDashView(admin)
                    };


                    dashboardWindow.Show();

                    CloseCurrentWindow();
                }
                else
                {
                    ErrorMessage = "Invalid username or password.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Login failed: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"Login error: {ex}");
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

            CloseCurrentWindow();
        }

        private bool CanLogin()
        {
            return !IsLoading &&
                   !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Password);
        }

        private void CloseCurrentWindow()
        {
            Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.DataContext == this)
                ?.Close();
        }
    }
}
