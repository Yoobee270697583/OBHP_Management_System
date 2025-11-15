using OBHP_Management_System.Models;
using OBHP_Management_System.ViewModels;
using System.Windows;

namespace OBHP_Management_System.Views.VisitorDash
{
    /// <summary>
    /// Interaction logic for VisitorDash.xaml
    /// </summary>
    public partial class VisitorDashView : Window
    {
        public VisitorDashView(Visitor? visitor = null)
        {
            InitializeComponent();
            DataContext = new VisitorDashViewModel(visitor);
        }
    }
}
