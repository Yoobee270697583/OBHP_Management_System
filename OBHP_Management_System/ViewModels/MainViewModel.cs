using OBHP_Management_System.Helpers;
using OBHP_Management_System.Services;
using OBHP_Management_System.ViewModels.Base;
using OBHP_Management_System.Views.AdminDashViews;
using System.Windows.Controls;

// This MainViewModel controls what the main window of the app is currently showing and
// listens for navigation messages from anywhere in the application.
//
// When another part of the app sends a navigation message, this view model reacts by
// switching the current screen or opening the correct window (such as the Admin dashboard).
//
// It also retrieves shared services through the ServiceLocator and keeps track of the
// currently active view so the UI updates automatically.


namespace OBHP_Management_System.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly DatabaseService _databaseService;
        private UserControl? _currentView;

        public MainViewModel()
        {
            _databaseService = ServiceLocator.Instance.GetService<DatabaseService>();

            // Subscribe to navigation messages
            MessengerService.Subscribe<NavigationMessage>(OnNavigationRequested);
        }

        public UserControl? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        private void OnNavigationRequested(NavigationMessage message)
        {
            if (message.ViewType == typeof(AdminShell))
            {
                var adminShell = new AdminShell();
                if (message.Data is Models.Admin admin &&
                    adminShell.DataContext is AdminDashViewModel vm)
                {
                    vm.CurrentAdmin = admin;
                }
                adminShell.Show();
            }
        }
    }
}
