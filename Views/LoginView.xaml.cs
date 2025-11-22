using Glimmer.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using System.Diagnostics;
using Windows.System;

namespace Glimmer.Views
{
    public sealed partial class LoginView : UserControl
    {
        private PasswordBox? _passwordBox;
        private TextBox? _emailBox;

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
            _emailBox = (TextBox?)this.FindName("EmailBox");
            Debug.WriteLine($"PasswordBox found: {_passwordBox != null}");
            Debug.WriteLine($"EmailBox found: {_emailBox != null}");
            
            // Focus the email box so user can start typing immediately
            if (_emailBox != null)
            {
                _emailBox.Focus(FocusState.Programmatic);
                Debug.WriteLine("EmailBox focused");
            }
            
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
            ExecuteLogin();
        }

        private void EmailBox_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            Debug.WriteLine($"EmailBox_KeyDown: Key={e.Key}");
            if (e.Key == VirtualKey.Enter)
            {
                Debug.WriteLine("Enter key pressed in EmailBox");
                ExecuteLogin();
                e.Handled = true;
            }
        }

        private void PasswordBox_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            Debug.WriteLine($"PasswordBox_KeyDown: Key={e.Key}");
            if (e.Key == VirtualKey.Enter)
            {
                Debug.WriteLine("Enter key pressed in PasswordBox");
                ExecuteLogin();
                e.Handled = true;
            }
        }

        private void ExecuteLogin()
        {
            Debug.WriteLine("ExecuteLogin called");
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
