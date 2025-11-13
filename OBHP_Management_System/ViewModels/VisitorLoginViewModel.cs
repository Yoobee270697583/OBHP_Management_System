using OBHP_Management_System.Commands;
using OBHP_Management_System.Services;
using OBHP_Management_System.Views.VisitorDash;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace OBHP_Management_System.ViewModels
{
    public class VisitorLoginViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        // ==================== PRIVATE FIELDS ====================
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _loginMessage = string.Empty;
        private bool _isLoginEnabled = true;

        // ==================== PUBLIC PROPERTIES ====================
        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged();
            }
        }
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }
        public string LoginMessage
        {
            get => _loginMessage;
            set
            {
                _loginMessage = value;
                OnPropertyChanged();
            }
        }
        public bool IsLoginEnabled
        {
            get => _isLoginEnabled;
            set
            {
                _isLoginEnabled = value;
                OnPropertyChanged();
            }
        }
        // ==================== COMMANDS ====================
        public ICommand LoginCommand { get; set; }
        public ICommand CreateAccountCommand { get; set; }
        public ICommand BackToMainCommand { get; set; }

        // ==================== CONSTRUCTOR ====================
        public VisitorLoginViewModel()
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
            CreateAccountCommand = new RelayCommand(
                executeMethod: (param) => CreateAccount(),
                CanExecuteMethod: (param) => true
            );
            BackToMainCommand = new RelayCommand(
              executeMethod: (param) => GoBackToMain(),
              CanExecuteMethod: (param) => true
            );
        }
        private void Login()
        {
            IsLoginEnabled = false;
            LoginMessage = "Logging In...";

            try
            {
                // Use Sample data for auth
                var visitor = SampleDataService.ValidateVisitorLogin(Email, Password);

                if (visitor != null)
                {
                    LoginMessage = "Login Successful";
                    // Navigate to visitor dashboard
                    var dashboardWindow = new VisitorDashView();

                    // Set datacontext with the logged-in visitor
                    dashboardWindow.DataContext = new VisitorDashViewModel(visitor);

                    dashboardWindow.Show();

                    // Close login window
                    Application.Current.Windows
                        .OfType<Window>()
                        .FirstOrDefault(w => w is Views.VisitorLoginView)
                        ?.Close();
                }
                else
                {
                    LoginMessage = "Invalid Email or password. Please try again.";
                }
            }
            catch (Exception ex)
            {
                LoginMessage = $"Login error: {ex.Message}";
            }
            finally
            {
                IsLoginEnabled = true;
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
        private void CreateAccount()
        {
            // Navigate to new visitor registration
            var newVisitorWindow = new Views.NewVisitorView();
            newVisitorWindow.Show();
        }
        private bool CanLogin()
        {
            return !string.IsNullOrWhiteSpace(Email) &&
                   !string.IsNullOrWhiteSpace(Password) &&
                   IsLoginEnabled;
        }
    }
}
