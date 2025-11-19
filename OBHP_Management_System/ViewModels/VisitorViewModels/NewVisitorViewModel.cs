using OBHP_Management_System.Commands;
using OBHP_Management_System.Models;
using OBHP_Management_System.Services;
using OBHP_Management_System.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace OBHP_Management_System.ViewModels
{
    public class NewVisitorViewModel : ViewModelBase
    {
        private readonly DatabaseService _databaseService;
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _email = string.Empty;
        private string _phoneNum = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isLoading = false;

        public NewVisitorViewModel()
        {
            _databaseService = ServiceLocator.Instance.GetService<DatabaseService>();
            InitializeCommands();
            InitializeInterests();
        }

        public string FirstName
        {
            get => _firstName;
            set
            {
                SetProperty(ref _firstName, value);
            }
        }
        public string LastName
        {
            get => _lastName;
            set
            {
                SetProperty(ref _lastName, value);
            }
        }
        public string Email
        {
            get => _email;
            set
            {
                SetProperty(ref _email, value);

            }
        }
        public string PhoneNum
        {
            get => _phoneNum;
            set
            {
                SetProperty(ref _phoneNum, value);
            }
        }
        public string Password
        {
            get => _password;
            set
            {
                SetProperty(ref _password, value);

            }
        }
        public string ConfirmedPassword
        {
            get => _confirmPassword;
            set
            {
                SetProperty(ref _confirmPassword, value);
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
            }
        }
        // Interests Property
        public ObservableCollection<InterestOption> AvailableInterests { get; set; } = new();
        // ==================== COMMANDS ====================
        public ICommand CreateVisitorCommand { get; set; } = null!;
        public ICommand BackToMainCommand { get; set; } = null!;

        // ==================== METHODS ====================
        private void InitializeCommands()
        {
            CreateVisitorCommand = new RelayCommand(
                executeMethod: _ => { _ = CreateAccountAsync(); },
                CanExecuteMethod: _ => CanCreateAccount()
            );
            BackToMainCommand = new RelayCommand(
                executeMethod: _ => BackToMain(),
                CanExecuteMethod: _ => true
            );
        }

        // Initialize Interests
        private void InitializeInterests()
        {
            var interests = new List<InterestOption>
            {
                new() { Name = "Kiwi Conservation", Icon = "🥝" },
                new() { Name = "Māori Culture & History", Icon = "🌺" },
                new() { Name = "Native Bird Watching", Icon = "🦜" },
                new() { Name = "Guided Educational Tours", Icon = "🎓" },
                new() { Name = "Nature Photography", Icon = "📷" },
                new() { Name = "Family Activities", Icon = "👨‍👩‍👧‍👦" },
                new() { Name = "Conservation Programs", Icon = "🌱" },
                new() { Name = "Hiking & Trails", Icon = "🥾" }
            };

            foreach (var interest in interests)
            {
                AvailableInterests.Add(interest);
            }
        }

        private async Task CreateAccountAsync()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                // Validation
                if (string.IsNullOrWhiteSpace(FirstName) ||
                    string.IsNullOrWhiteSpace(LastName) ||
                    string.IsNullOrWhiteSpace(Email) ||
                    string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "Please fill in all required fields.";
                    return;
                }

                if (!IsValidEmail(Email))
                {
                    ErrorMessage = "Please enter a valid email address.";
                    return;
                }

                if (Password != ConfirmedPassword)
                {
                    ErrorMessage = "Passwords do not match.";
                    return;
                }

                if (Password.Length < 6)
                {
                    ErrorMessage = "Password must be at least 6 characters long.";
                    return;
                }

                // Check if email already exists
                var existingVisitor = await _databaseService.Visitors.GetByEmailAsync(Email.Trim().ToLower());
                if (existingVisitor != null)
                {
                    ErrorMessage = "An account with this email already exists.";
                    return;
                }

                System.Diagnostics.Debug.WriteLine($"📝 Creating new visitor account for: {Email}");

                // Get selected Interests
                var selectedInterests = AvailableInterests
                    .Where(i => i.IsSelected)
                    .Select(i => i.Name)
                    .ToList();

                // Create new visitor
                var newVisitor = new Visitor
                {
                    FirstName = FirstName.Trim(),
                    LastName = LastName.Trim(),
                    Email = Email.Trim().ToLower(),
                    PhoneNum = PhoneNum?.Trim() ?? string.Empty,
                    PasswordHash = Password,
                    RegistrationDate = DateTime.Now,
                    IsActive = true,
                    Interests = string.Join(", ", selectedInterests) // add interests as comma seperated string
                };

                // Add to database
                var createdVisitor = await _databaseService.Visitors.AddAsync(newVisitor);

                System.Diagnostics.Debug.WriteLine($"✅ Visitor account created: {createdVisitor.FullName}");
                var interestsMessage = selectedInterests.Any()
                    ? $"\n\nInterests: {string.Join(", ", selectedInterests)}"
                    : "";

                // Show success message
                MessageBox.Show(
                    $"Account created successfully!\n\nWelcome, {createdVisitor.FullName}!\nYou can now log in with your email.",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Close window and return to login
                BackToMain();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to create account: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"💥 Account creation error: {ex}");
                MessageBox.Show($"Account creation error:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }


        private void BackToMain()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();

            CloseCurrentWindow();
        }

        private bool CanCreateAccount()
        {
            return !IsLoading &&
                   !string.IsNullOrWhiteSpace(FirstName) &&
                   !string.IsNullOrWhiteSpace(LastName) &&
                   !string.IsNullOrWhiteSpace(Email) &&
                   !string.IsNullOrWhiteSpace(Password) &&
                   !string.IsNullOrWhiteSpace(ConfirmedPassword);
        }
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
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
