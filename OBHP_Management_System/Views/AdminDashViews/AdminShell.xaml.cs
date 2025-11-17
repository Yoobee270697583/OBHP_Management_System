using OBHP_Management_System.Models;
using OBHP_Management_System.ViewModels;
using System.Windows;

namespace OBHP_Management_System.Views.AdminDashViews
{
    public partial class AdminShell : Window
    {
        public AdminShell(Admin? admin = null)
        {
            InitializeComponent();
            DataContext = new AdminDashViewModel(admin);
        }
    }
}
