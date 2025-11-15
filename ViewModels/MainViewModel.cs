using OBHP_Management_System.ViewModels.Base;
using OBHP_Management_System.Services;
using OBHP_Management_System.Helpers;
using OBHP_Management_System.Views;
using System.Windows.Controls;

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
            
            // You can set initial view here if needed
            // CurrentView = new SomeInitialView();
        }

        public UserControl? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        private void OnNavigationRequested(NavigationMessage message)
        {
            if (message.ViewType == typeof(AdminDashView))
            {
                var adminDashView = new AdminDashView();
                if (message.Data is Admin admin && adminDashView.DataContext is AdminDashViewModel vm)
                {
                    vm.CurrentAdmin = admin;
                }
                CurrentView = adminDashView;
            }
            // Add other navigation cases as needed
        }
    }
}