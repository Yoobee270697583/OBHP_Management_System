using OBHP_Management_System.Helpers;
using OBHP_Management_System.Services;
using OBHP_Management_System.ViewModels.Base;
using OBHP_Management_System.Views.AdminDashViews;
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
