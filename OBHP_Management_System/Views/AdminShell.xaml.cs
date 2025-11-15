using OBHP_Management_System.Models;
using OBHP_Management_System.ViewModels;
using System.Windows.Controls;

namespace OBHP_Management_System.Views
{
    public partial class AdminDashView : UserControl
    {
        public AdminDashView(Admin? admin = null)
        {
            InitializeComponent();
            DataContext = new AdminDashViewModel(admin);
        }
    }
}
