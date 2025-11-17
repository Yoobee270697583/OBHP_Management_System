using OBHP_Management_System.Services;
using System.Windows;

namespace OBHP_Management_System
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Initialize and register database service
            var databaseService = new DatabaseService();
            ServiceLocator.Instance.RegisterService(databaseService);
        }
    }
}