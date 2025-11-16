using OBHP_Management_System.Commands;
using OBHP_Management_System.Models;
using OBHP_Management_System.Services;
using OBHP_Management_System.ViewModels.Base;
using OBHP_Management_System.Views.AdminDashViews;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace OBHP_Management_System.ViewModels
{
    public class AdminDashViewModel : ViewModelBase
    {
        private readonly DatabaseService _databaseService;
        private object? _currentView;
        private Admin? _currentAdmin;
        private ObservableCollection<Visitor> _visitors = new();
        private ObservableCollection<Event> _events = new();
        private bool _isLoading = false;

        // ==================== CONSTRUCTOR ==================== 
        public AdminDashViewModel(Admin? admin = null)
        {
            System.Diagnostics.Debug.WriteLine("🏗️ AdminDashViewModel constructor started");
            _databaseService = ServiceLocator.Instance.GetService<DatabaseService>();
            _currentAdmin = admin;

            System.Diagnostics.Debug.WriteLine($"   Admin: {(_currentAdmin != null ? $"{_currentAdmin.FirstName} {_currentAdmin.LastName}" : "NULL")}");

            InitializeCommands();
            System.Diagnostics.Debug.WriteLine("   Commands initialized");

            // ✅ Don't navigate or load data in constructor - let the view handle that
            System.Diagnostics.Debug.WriteLine("✅ AdminDashViewModel constructor finished");
        }
        // ==================== PROPERTIES ==================== 
        public Admin? CurrentAdmin
        {
            get => _currentAdmin;
            set
            {
                SetProperty(ref _currentAdmin, value);
                OnPropertyChanged(nameof(WelcomeMessage));
            }
        }

        public object? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public ObservableCollection<Visitor> Visitors
        {
            get => _visitors;
            set => SetProperty(ref _visitors, value);
        }

        public ObservableCollection<Event> Events
        {
            get => _events;
            set => SetProperty(ref _events, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        // Computed Properties
        public string WelcomeMessage => CurrentAdmin != null
            ? $"Welcome, {CurrentAdmin.FirstName} {CurrentAdmin.LastName}"
            : "Welcome Admin";
        public int TotalVisitors => Visitors?.Count ?? 0;
        public int TotalEvents => Events?.Count ?? 0;
        public int ActiveEvents => Events?.Count(e => e.IsActive) ?? 0;

        // ==================== COMMANDS ====================
        public ICommand NavigateToDashboardCommand { get; private set; } = null!;
        public ICommand NavigateToVisitorsCommand { get; private set; } = null!;
        public ICommand NavigateToEventsCommand { get; private set; } = null!;
        public ICommand NavigateToAnalyticsCommand { get; private set; } = null!;
        public ICommand NavigateToMarketingCommand { get; private set; } = null!;
        public ICommand NavigateToSettingsCommand { get; private set; } = null!;
        public ICommand LogoutCommand { get; private set; } = null!;

        // ==================== METHODS ====================
        private void InitializeCommands()
        {
            NavigateToDashboardCommand = new RelayCommand(NavigateToDashboard, CanNavigate);
            NavigateToVisitorsCommand = new RelayCommand(NavigateToVisitors, CanNavigate);
            NavigateToEventsCommand = new RelayCommand(NavigateToEvents, CanNavigate);
            NavigateToAnalyticsCommand = new RelayCommand(NavigateToAnalytics, CanNavigate);
            NavigateToMarketingCommand = new RelayCommand(NavigateToMarketing, CanNavigate);
            NavigateToSettingsCommand = new RelayCommand(NavigateToSettings, CanNavigate);
            LogoutCommand = new RelayCommand(Logout, CanNavigate);
        }
        private async Task LoadDataAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("📥 LoadDataAsync started");
                IsLoading = true;

                System.Diagnostics.Debug.WriteLine("   Loading visitors...");
                var visitors = await _databaseService.Visitors.GetAllAsync();
                System.Diagnostics.Debug.WriteLine($"   Loaded {visitors.Count} visitors");

                System.Diagnostics.Debug.WriteLine("   Loading events...");
                var events = await _databaseService.Events.GetAllAsync();
                System.Diagnostics.Debug.WriteLine($"   Loaded {events.Count} events");

                Visitors = new ObservableCollection<Visitor>(visitors);
                Events = new ObservableCollection<Event>(events);

                // Notify computed properties
                OnPropertyChanged(nameof(TotalVisitors));
                OnPropertyChanged(nameof(TotalEvents));
                OnPropertyChanged(nameof(ActiveEvents));

                System.Diagnostics.Debug.WriteLine("✅ LoadDataAsync complete");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"💥 LoadDataAsync error: {ex.Message}");
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }
        public async Task RefreshDataAsync()
        {
            await LoadDataAsync();
        }

        // Navigation methods
        private void NavigateToDashboard(object? parameter)
        {
            // TODO: Create DashboardContentView
            // CurrentView = new DashboardContentView();
            MessageBox.Show("Dashboard view coming soon!", "Info",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void NavigateToVisitors(object? parameter)
        {
            System.Diagnostics.Debug.WriteLine("📄 Creating AllVisitorsView...");
            CurrentView = new AllVisitorsView();
            System.Diagnostics.Debug.WriteLine("✅ AllVisitorsView created");
        }

        private void NavigateToEvents(object? parameter)
        {
            // TODO: Create AllEventsView
            // CurrentView = new AllEventsView();
            MessageBox.Show("Events view coming soon!", "Info",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void NavigateToAnalytics(object? parameter)
        {
            // TODO: Create AnalyticsView
            MessageBox.Show("Analytics view coming soon!", "Info",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void NavigateToMarketing(object? parameter)
        {
            // TODO: Create MarketingView
            MessageBox.Show("Marketing view coming soon!", "Info",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void NavigateToSettings(object? parameter)
        {
            // TODO: Create SettingsView
            MessageBox.Show("Settings view coming soon!", "Info",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Logout(object? parameter)
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Close current window and open main window
                var mainWindow = new MainWindow();
                mainWindow.Show();

                // Close the admin dashboard window
                Application.Current.Windows
                    .OfType<AdminShell>()
                    .FirstOrDefault()
                    ?.Close();
            }
        }

        private bool CanNavigate(object? parameter)
        {
            return !IsLoading; // Can navigate only when not loading
        }
    }
}