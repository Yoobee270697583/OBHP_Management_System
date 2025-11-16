using OBHP_Management_System.Commands;
using OBHP_Management_System.Services;
using OBHP_Management_System.ViewModels.Base;
using OBHP_Management_System.Views.AdminDashViews;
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
                executeMethod: _ => { _ = LoginAsync(); },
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
                    System.Diagnostics.Debug.WriteLine("❌ Empty credentials");
                    return;
                }

                System.Diagnostics.Debug.WriteLine("📡 Calling ValidateLoginAsync...");

                // ✅ Add ConfigureAwait(false) to avoid deadlock
                var admin = await _databaseService.Admins
                    .ValidateLoginAsync(Username, Password)
                    .ConfigureAwait(false);

                System.Diagnostics.Debug.WriteLine($"📊 Admin result: {(admin != null ? $"✅ Found - {admin.FirstName} {admin.LastName}" : "❌ NULL")}");

                if (admin != null)
                {
                    System.Diagnostics.Debug.WriteLine("🪟 Creating AdminShell window...");

                    // ✅ Use Dispatcher to get back to UI thread for window operations
                    await Application.Current.Dispatcher.InvokeAsync(() =>
                    {
                        var dashboardWindow = new AdminShell(admin)
                        {
                            WindowStartupLocation = WindowStartupLocation.CenterScreen
                        };

                        System.Diagnostics.Debug.WriteLine("🎬 Showing AdminShell window...");
                        dashboardWindow.Show();

                        System.Diagnostics.Debug.WriteLine("🚪 Closing login window...");
                        CloseCurrentWindow();
                    });

                    System.Diagnostics.Debug.WriteLine("✅ Login complete!");
                }
                else
                {
                    // ✅ Use Dispatcher for UI updates
                    await Application.Current.Dispatcher.InvokeAsync(() =>
                    {
                        ErrorMessage = "Invalid username or password.";
                    });
                    System.Diagnostics.Debug.WriteLine("❌ Invalid credentials");
                }
            }
            catch (Exception ex)
            {
                // ✅ Use Dispatcher for UI updates
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    ErrorMessage = $"Login failed: {ex.Message}";
                });
                System.Diagnostics.Debug.WriteLine($"💥 Login error: {ex}");
                System.Diagnostics.Debug.WriteLine($"   Stack trace: {ex.StackTrace}");

                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    MessageBox.Show($"Login error:\n{ex.Message}\n\n{ex.StackTrace}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                });
            }
            finally
            {
                System.Diagnostics.Debug.WriteLine("🏁 LoginAsync finally block");
                // ✅ Use Dispatcher for UI property updates
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    IsLoading = false;
                });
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
