using System;
using System.Threading.Tasks;
using Glimmer.Models;
using Glimmer.Services;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Windows.Graphics;

namespace Glimmer
{
    public sealed partial class MainWindow : Window
    {
        private readonly ITokenCacheService _tokenCache;
        private readonly INavigationService _navigationService;
        private MainWindowViewModel? _dashboardViewModel;
        private LoginViewModel? _loginViewModel;
        private bool _isInitialized = false;

        public MainWindow()
        {
            InitializeComponent();
            ExtendsContentIntoTitleBar = true;

            // Setup window sizing and positioning
            this.AppWindow.Resize(new SizeInt32(800, 800));
            var displayArea = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary);
            var centerPoint = displayArea.WorkArea;
            int x = centerPoint.X + (centerPoint.Width - 800) / 2;
            int y = centerPoint.Y + (centerPoint.Height - 800) / 2;
            this.AppWindow.Move(new PointInt32(x, y));

            // Create services
            _tokenCache = new TokenCacheService();
            _navigationService = new NavigationService(ContentArea);

            // Handle window close
            this.Closed += MainWindow_Closed;

            // Subscribe to Activated event to initialize after UI is ready
            this.Activated += MainWindow_Activated;
        }

        private async void MainWindow_Activated(object sender, WindowActivatedEventArgs args)
        {
            // Only initialize once
            if (_isInitialized) return;
            _isInitialized = true;

            System.Diagnostics.Debug.WriteLine("MainWindow activated, starting initialization");
            await InitializeAppAsync();
        }

        private async Task InitializeAppAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("InitializeAppAsync started");
                
                // Try to load cached token
                var (cachedTicket, cachedEmail, cachedUserId) = await _tokenCache.LoadTokenAsync();

                System.Diagnostics.Debug.WriteLine($"Cached token loaded: Ticket={cachedTicket != null}, Email={cachedEmail}, UserId={cachedUserId}");

                if (cachedTicket != null && _tokenCache.HasValidToken() && cachedEmail != null)
                {
                    System.Diagnostics.Debug.WriteLine("Token is valid, showing dashboard directly");
                    // Token is valid, show dashboard immediately
                    // Use cached userId if available, otherwise extract from email
                    var userId = !string.IsNullOrEmpty(cachedUserId) ? cachedUserId : cachedEmail.Split('@')[0];
                    ShowDashboard(cachedTicket, cachedEmail, userId);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("No valid cached token found, showing login");
                    // No valid token, show login
                    ShowLogin();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error during app initialization: {ex}");
                // On any error, show login screen
                ShowLogin();
            }
        }

        private void ShowLogin()
        {
            System.Diagnostics.Debug.WriteLine("Showing login view");
            _loginViewModel = new LoginViewModel(_tokenCache);
            _loginViewModel.LoginSuccess += LoginViewModel_LoginSuccess;
            _navigationService.Navigate(ViewType.Login, _loginViewModel);
        }

        private void ShowDashboard(LLLULoginResponseAuthTicket ticket, string email, string userId)
        {
            System.Diagnostics.Debug.WriteLine($"Showing dashboard for {email} with userId: {userId}");
            _dashboardViewModel = new MainWindowViewModel(ticket, email, userId, _tokenCache);
            _dashboardViewModel.LogoutRequested += DashboardViewModel_LogoutRequested;
            _navigationService.Navigate(ViewType.Dashboard, _dashboardViewModel);
        }

        private async void LoginViewModel_LoginSuccess(object? sender, LoginSuccessEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"Login successful for {e.Email}");
            
            try
            {
                // Load cached token (it was just saved during login)
                var (cachedTicket, cachedEmail, cachedUserId) = await _tokenCache.LoadTokenAsync();

                if (cachedTicket != null && cachedEmail != null)
                {
                    var userId = !string.IsNullOrEmpty(cachedUserId) ? cachedUserId : cachedEmail.Split('@')[0];
                    ShowDashboard(cachedTicket, cachedEmail, userId);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Failed to load token after login");
                    ShowLogin();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error after login success: {ex}");
                // If there's an error, show login again
                ShowLogin();
            }
        }

        private async void DashboardViewModel_LogoutRequested(object? sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("Logout requested");
            _dashboardViewModel?.Cleanup();
            await _tokenCache.ClearTokenAsync();
            ShowLogin();
        }

        private void MainWindow_Closed(object? sender, WindowEventArgs args)
        {
            _dashboardViewModel?.Cleanup();
        }
    }
}
