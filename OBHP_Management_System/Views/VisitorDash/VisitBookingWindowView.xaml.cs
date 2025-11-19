using OBHP_Management_System.Models;
using OBHP_Management_System.ViewModels.VisitorViewModels;
using System.Windows;

namespace OBHP_Management_System.Views.VisitorDash
{
    /// <summary>
    /// Interaction logic for VisitBookingWindowView.xaml
    /// </summary>
    public partial class VisitBookingWindowView : Window
    {
        public VisitBookingWindowView(Visitor currentVisitor)
        {
            InitializeComponent();
            DataContext = new VisitBookingWindowViewModel(this, currentVisitor);
        }
    }
}
