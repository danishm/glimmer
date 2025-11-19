using Glimmer.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Diagnostics;

namespace Glimmer.Views
{
    public sealed partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            this.InitializeComponent();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainWindowViewModel viewModel)
            {
                Debug.WriteLine("Logout button clicked");
                // Raise the LogoutRequested event
                viewModel.OnLogoutRequested();
            }
        }
    }
}
