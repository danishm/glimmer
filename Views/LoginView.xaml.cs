using Glimmer.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Diagnostics;

namespace Glimmer.Views
{
    public sealed partial class LoginView : UserControl
    {
        private PasswordBox? _passwordBox;

        public LoginView()
        {
            this.InitializeComponent();
            Debug.WriteLine("LoginView constructor called");
            Loaded += LoginView_Loaded;
        }

        private void LoginView_Loaded(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine("LoginView Loaded event fired");
            _passwordBox = (PasswordBox?)this.FindName("PasswordBox");
            Debug.WriteLine($"PasswordBox found: {_passwordBox != null}");
            
            if (DataContext is LoginViewModel vm)
            {
                Debug.WriteLine($"DataContext is LoginViewModel: {vm.Email}");
            }
            else
            {
                Debug.WriteLine($"DataContext type: {DataContext?.GetType().Name ?? "null"}");
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine("LoginButton_Click called");
            if (DataContext is LoginViewModel viewModel && _passwordBox != null)
            {
                Debug.WriteLine($"Executing login with email: {viewModel.Email}");
                viewModel.Password = _passwordBox.Password;
                viewModel.LoginCommand.Execute(null);
            }
            else
            {
                Debug.WriteLine($"Cannot execute login: viewModel={DataContext is LoginViewModel}, passwordBox={_passwordBox != null}");
            }
        }
    }
}
