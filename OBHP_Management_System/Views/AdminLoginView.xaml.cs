using OBHP_Management_System.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace OBHP_Management_System.Views
{
    /// <summary>
    /// Interaction logic for AdminLoginView.xaml
    /// </summary>
    public partial class AdminLoginView : Window
    {
        public AdminLoginView()
        {
            InitializeComponent();
            DataContext = new AdminLoginViewModel(); // Add this line
        }

        // Add password handling for PasswordBox
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is AdminLoginViewModel viewModel && sender is PasswordBox passwordBox)
            {
                viewModel.Password = passwordBox.Password;
            }
        }
    }
}
