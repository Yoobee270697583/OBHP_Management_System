using OBHP_Management_System.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace OBHP_Management_System.Views
{
    /// <summary>
    /// Interaction logic for VisitorLoginView.xaml
    /// </summary>
    public partial class VisitorLoginView : Window
    {
        public VisitorLoginView()
        {
            InitializeComponent();
            DataContext = new VisitorLoginViewModel();
        }
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is VisitorLoginViewModel viewModel && sender is PasswordBox passwordBox)
            {
                viewModel.Password = passwordBox.Password;
            }
        }
    }
}
