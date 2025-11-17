using OBHP_Management_System.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace OBHP_Management_System.Views
{
    /// <summary>
    /// Interaction logic for NewVisitorView.xaml
    /// </summary>
    public partial class NewVisitorView : Window
    {
        public NewVisitorView()
        {
            InitializeComponent();
            DataContext = new NewVisitorViewModel();
        }
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is NewVisitorViewModel viewModel && sender is PasswordBox passwordBox)
            {
                viewModel.Password = passwordBox.Password;
            }
        }

        private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is NewVisitorViewModel viewModel && sender is PasswordBox passwordBox)
            {
                viewModel.ConfirmedPassword = passwordBox.Password;
            }
        }
    }
}
