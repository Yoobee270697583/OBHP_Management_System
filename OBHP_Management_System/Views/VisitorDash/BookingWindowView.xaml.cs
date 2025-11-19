using OBHP_Management_System.Models;
using OBHP_Management_System.ViewModels;
using System.Windows;

namespace OBHP_Management_System.Views.VisitorDash
{
    /// <summary>
    /// Interaction logic for BookingWindowView.xaml
    /// </summary>
    public partial class BookingWindowView : Window
    {
        public BookingWindowView(Visitor currentVisitor, Event? preSelectedEvent = null)
        {
            InitializeComponent();
            DataContext = new BookingWindowViewModel(this, currentVisitor, preSelectedEvent);
        }
    }
}
