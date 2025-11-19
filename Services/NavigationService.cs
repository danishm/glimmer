using System;
using Glimmer.Views;
using Microsoft.UI.Xaml.Controls;

namespace Glimmer.Services
{
    public enum ViewType
    {
        Login,
        Dashboard
    }

    public interface INavigationService
    {
        void Navigate(ViewType view, object? parameter = null);
    }

    public class NavigationService : INavigationService
    {
        private readonly ContentControl _contentArea;

        public NavigationService(ContentControl contentArea)
        {
            _contentArea = contentArea;
        }

        public void Navigate(ViewType view, object? parameter = null)
        {
            UserControl? userControl = view switch
            {
                ViewType.Login => new LoginView(),
                ViewType.Dashboard => new DashboardView(),
                _ => throw new InvalidOperationException($"Unknown view type: {view}")
            };

            _contentArea.Content = userControl;

            // Set DataContext on the UserControl, not the ContentControl
            if (parameter is not null && userControl != null)
            {
                userControl.DataContext = parameter;
            }
        }
    }
}
