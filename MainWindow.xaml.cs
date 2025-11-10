using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;
using System.Diagnostics;
using System.Threading.Tasks;
using Glimmer.Services;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Glimmer
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Kick off a background test of the ManagedClient when the window loads.
            // Uses placeholder credentials — replace with valid credentials when testing.
            _ = TestManagedClientAsync();
        }

        private static async Task TestManagedClientAsync()
        {
            try
            {
                // Remove 'using' since ManagedClient does not implement IDisposable.
                var client = new ManagedClient("danish.mujeeb@gmail.com", "Brickelk19!"); // IDE0090: 'new' expression can be simplified
                var last = await client.GetLastValueAsync().ConfigureAwait(false);
                Debug.WriteLine($"ManagedClient test: Last BG value={last.Value}, timestamp={last.Timestamp}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ManagedClient test failed: {ex}");
            }
        }
    }
}
