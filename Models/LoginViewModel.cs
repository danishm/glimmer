using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Glimmer.Services;

namespace Glimmer.Models
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly ITokenCacheService _tokenCache;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private bool _isLoading = false;
        private string _errorMessage = string.Empty;

        public string Email
        {
            get => _email;
            set 
            { 
                if (_email != value)
                {
                    _email = value; 
                    OnPropertyChanged();
                    ((RelayCommand)LoginCommand).RaiseCanExecuteChanged();
                }
            }
        }

        public string Password
        {
            get => _password;
            set 
            { 
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged();
                    ((RelayCommand)LoginCommand).RaiseCanExecuteChanged();
                }
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set 
            { 
                if (_isLoading != value)
                {
                    _isLoading = value; 
                    OnPropertyChanged();
                    ((RelayCommand)LoginCommand).RaiseCanExecuteChanged();
                }
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set 
            { 
                if (_errorMessage != value)
                {
                    _errorMessage = value; 
                    OnPropertyChanged();
                }
            }
        }

        public ICommand LoginCommand { get; }

        public event EventHandler<LoginSuccessEventArgs>? LoginSuccess;

        public LoginViewModel(ITokenCacheService tokenCache)
        {
            _tokenCache = tokenCache;
            LoginCommand = new RelayCommand(LoginExecute, CanLogin);
            
            Debug.WriteLine("LoginViewModel created");
        }

        private async void LoginExecute()
        {
            if (!CanLogin()) return;

            IsLoading = true;
            ErrorMessage = string.Empty;

            try
            {
                Debug.WriteLine($"Attempting login for {Email}");
                
                // Validate credentials by attempting to connect
                var managedClient = new ManagedClient(Email, Password, _tokenCache);
                var _ = await managedClient.GetLastValueAsync();

                Debug.WriteLine($"Login successful for {Email}");
                
                // Success - notify listener
                LoginSuccess?.Invoke(this, new LoginSuccessEventArgs(Email, Password));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Login failed: {ex}");
                ErrorMessage = $"Login failed: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private bool CanLogin()
        {
            bool canLogin = !string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(Password) && !IsLoading;
            Debug.WriteLine($"CanLogin check: {canLogin} (Email={!string.IsNullOrWhiteSpace(Email)}, Password={!string.IsNullOrWhiteSpace(Password)}, IsLoading={IsLoading})");
            return canLogin;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class LoginSuccessEventArgs : EventArgs
    {
        public string Email { get; }
        public string Password { get; }

        public LoginSuccessEventArgs(string email, string password)
        {
            Email = email;
            Password = password;
        }
    }
}
