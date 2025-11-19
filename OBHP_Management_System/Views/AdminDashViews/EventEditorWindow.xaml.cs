using OBHP_Management_System.Models;
using OBHP_Management_System.ViewModels.AdminViewModels;
using System.Windows;

namespace OBHP_Management_System.Views.AdminDashViews
{
    /// <summary>
    /// Interaction logic for EventEditorWindow.xaml
    /// </summary>
    public partial class EventEditorWindow : Window
    {
        public EventEditorWindow(Event? eventToEdit = null)
        {
            InitializeComponent();
            DataContext = new EventEditorViewModel(this, eventToEdit);
        }
    }
}
