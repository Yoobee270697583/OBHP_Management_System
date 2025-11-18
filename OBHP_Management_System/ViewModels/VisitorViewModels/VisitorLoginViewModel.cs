using OBHP_Management_System.Commands;
using OBHP_Management_System.Services;
using OBHP_Management_System.ViewModels.Base;
using OBHP_Management_System.Views.VisitorDash;
using System.Windows;
using System.Windows.Input;

namespace OBHP_Management_System.ViewModels
{
    public class VisitorLoginViewModel : ViewModelBase
    {
        private readonly DatabaseService _databaseService;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isLoading = false;

        // ==================== CONSTRUCTOR ====================
        public VisitorLoginViewModel()
        {
            _databaseService = ServiceLocator.Instance.GetService<DatabaseService>();
            InitializeCommands();
        }

        // ==================== PROPERTIES ====================
        public string Email
        {
            get => _email;
            set
            {
                SetProperty(ref _email, value);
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
        public ICommand LoginCommand { get; private set; } = null!;
        public ICommand CreateAccountCommand { get; private set; } = null!;
        public ICommand BackToMainCommand { get; private set; } = null!;

        // ==================== METHODS ====================
        private void InitializeCommands()
        {
            LoginCommand = new RelayCommand(
                executeMethod: async _ => await LoginAsync(),
                CanExecuteMethod: _ => CanLogin()
            );

            CreateAccountCommand = new RelayCommand(
                executeMethod: _ => CreateAccount(),
                CanExecuteMethod: _ => true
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

                System.Diagnostics.Debug.WriteLine($"🔐 Visitor login attempt - Email: '{Email}'");

                if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "Please enter both email and password.";
                    System.Diagnostics.Debug.WriteLine("❌ Login failed: Empty credentials");
                    return;
                }

                var visitor = await _databaseService.Visitors.ValidateLoginAsync(Email, Password);

                System.Diagnostics.Debug.WriteLine($"📊 Visitor result: {(visitor != null ? $"✅ Found - {visitor.FullName}" : "❌ NULL")}");

                if (visitor != null)
                {
                    System.Diagnostics.Debug.WriteLine($"✅ Login successful for: {visitor.Email}");

                    // ✅ FIX: Open VisitorDashView directly (it's already a Window!)
                    var dashboardWindow = new VisitorDashView(visitor)
                    {
                        WindowStartupLocation = WindowStartupLocation.CenterScreen
                    };

                    dashboardWindow.Show();
                    CloseCurrentWindow();
                }
                else
                {
                    ErrorMessage = "Invalid email or password. Please try again.";
                    System.Diagnostics.Debug.WriteLine("❌ Login failed: Invalid credentials");
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Login failed: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"💥 Login error: {ex}");
                MessageBox.Show($"Login error:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void CreateAccount()
        {
            var newVisitorWindow = new Views.NewVisitorView();
            newVisitorWindow.ShowDialog();
        }

        private void GoBackToMain()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();

            CloseCurrentWindow();
        }

        private void CloseCurrentWindow()
        {
            Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.DataContext == this)
                ?.Close();
        }

        private bool CanLogin()
        {
            return !IsLoading &&
                   !string.IsNullOrWhiteSpace(Email) &&
                   !string.IsNullOrWhiteSpace(Password);
        }
    }
}