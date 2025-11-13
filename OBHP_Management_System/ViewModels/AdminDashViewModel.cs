using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using OBHP_Management_System.Models;
using OBHP_Management_System.Views.AdminDashViews;
using OBHP_Management_System.Commands;

namespace OBHP_Management_System.ViewModels
{
    public class AdminDashViewModel : INotifyPropertyChanged
    {
        private object _currentView;
        private Admin _currentAdmin;

        public Admin CurrentAdmin
        {
            get => _currentAdmin;
            set
            {
                _currentAdmin = value;
                OnPropertyChanged();
            }
        }

        public object CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        // Navigation Commands
        public ICommand NavigateToDashboardCommand { get; }
        public ICommand NavigateToVisitorsCommand { get; }
        public ICommand NavigateToEventsCommand { get; }
        public ICommand NavigateToAnalyticsCommand { get; }
        public ICommand NavigateToMarketingCommand { get; }
        public ICommand NavigateToSettingsCommand { get; }
        public ICommand LogoutCommand { get; }

        public AdminDashViewModel()
        {
            // Initialize commands - adjusted for your RelayCommand signature
            NavigateToDashboardCommand = new RelayCommand(NavigateToDashboard, CanNavigate);
            NavigateToVisitorsCommand = new RelayCommand(NavigateToVisitors, CanNavigate);
            NavigateToEventsCommand = new RelayCommand(NavigateToEvents, CanNavigate);
            NavigateToAnalyticsCommand = new RelayCommand(NavigateToAnalytics, CanNavigate);
            NavigateToMarketingCommand = new RelayCommand(NavigateToMarketing, CanNavigate);
            NavigateToSettingsCommand = new RelayCommand(NavigateToSettings, CanNavigate);
            LogoutCommand = new RelayCommand(Logout, CanNavigate);

            // Set default view to Visitors (since Dashboard doesn't exist yet)
            NavigateToVisitors(null);

            // Load current admin
            LoadCurrentAdmin();
        }

        // All navigation methods now accept object parameter
        private void NavigateToDashboard(object parameter)
        {
            // TODO: Create DashboardContentView
            // CurrentView = new DashboardContentView();
        }

        private void NavigateToVisitors(object parameter)
        {
            CurrentView = new AllVisitorsView();
        }

        private void NavigateToEvents(object parameter)
        {
            // TODO: Create AllEventsView
            // CurrentView = new AllEventsView();
        }

        private void NavigateToAnalytics(object parameter)
        {
            // TODO: Create AnalyticsView
        }

        private void NavigateToMarketing(object parameter)
        {
            // TODO: Create MarketingView
        }

        private void NavigateToSettings(object parameter)
        {
            // TODO: Create SettingsView
        }

        private void Logout(object parameter)
        {
            // Implement logout logic
        }

        // CanExecute predicate for all commands
        private bool CanNavigate(object parameter)
        {
            return true; // Can always navigate
        }

        private void LoadCurrentAdmin()
        {
            // Replace with actual logged-in admin from your authentication system
            CurrentAdmin = new Admin
            {
                FirstName = "John",
                LastName = "Smith",
                Email = "john.smith@obhp.com",
                JobTitle = "Park Lead",
                // ProfilePicture = "path/to/image.jpg"
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}