using OBHP_Management_System.Models;
using OBHP_Management_System.ViewModels.VisitorViewModels;
using System.Windows;

namespace OBHP_Management_System.Views.VisitorDash
{
    /// <summary>
    /// Interaction logic for AttractionDetailsView.xaml
    /// </summary>
    public partial class AttractionDetailsView : Window
    {
        public AttractionDetailsView(Attraction attraction)
        {
            InitializeComponent();
            DataContext = new AttractionDetailsViewModel(this, attraction);
        }
    }
}
