using OBHP_Management_System.Models;
using OBHP_Management_System.ViewModels.VisitorViewModels;
using System.Windows;

namespace OBHP_Management_System.Views.VisitorDash
{
    /// <summary>
    /// Interaction logic for EventDetailsWindow.xaml
    /// </summary>
    public partial class EventDetailsWindow : Window
    {
        public EventDetailsWindow(Event eventToDisplay, Visitor? currentVisitor = null)
        {
            InitializeComponent();
            DataContext = new EventDetailsViewModel(this, eventToDisplay, currentVisitor);
        }
    }
}
