using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Glimmer.Services;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Windowing; // Add this using directive at the top of the file

namespace Glimmer
{
    public sealed partial class MainWindow : Window
    {
        private readonly ManagedClient _managedClient;
        private readonly DispatcherQueue _uiDispatcher;
        private DispatcherQueueTimer? _timer;
        private bool _isUpdating;

        public MainWindow()
        {
            InitializeComponent();
            ExtendsContentIntoTitleBar = true;  // enable modern window title
            this.AppWindow.Resize(new Windows.Graphics.SizeInt32(800, 800));

            // center it on screen
            var displayArea = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary);
            var centerPoint = displayArea.WorkArea;
            int x = centerPoint.X + (centerPoint.Width - 800) / 2;
            int y = centerPoint.Y + (centerPoint.Height - 800) / 2;
            this.AppWindow.Move(new Windows.Graphics.PointInt32(x, y));

            // create and reuse the ManagedClient instance (replace with secure credentials / config)
            _managedClient = new ManagedClient("danish.mujeeb@gmail.com", "Brickelk19!");

            // capture UI dispatcher and create a DispatcherQueueTimer to update once per second
            _uiDispatcher = DispatcherQueue.GetForCurrentThread() ?? throw new InvalidOperationException("No UI dispatcher available");
            _timer = _uiDispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromMinutes(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();

            // do an immediate load as well
            _ = LoadAndShowGlucoseAsync();

            // subscribe to the Closed event
            this.Closed += MainWindow_Closed;
        }

        private void MainWindow_Closed(object? sender, WindowEventArgs args)
        {
            // stop timer to clean up background work
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Tick -= Timer_Tick;
                _timer = null;
            }
        }

        private async void Timer_Tick(object? sender, object? args)
        {
            // fire-and-forget timer handler — avoid reentrancy
            await LoadAndShowGlucoseAsync().ConfigureAwait(false);
        }

        private async Task LoadAndShowGlucoseAsync()
        {
            if (_isUpdating) return;
            _isUpdating = true;

            try
            {
                // reuse the ManagedClient instance
                var last = await _managedClient.GetLastValueAsync();

                var valueFormatted = $"{last.Value}";
                // Fix: Convert LLUTimestamp to DateTime, then use ToLocalTime()
                var timestampFormatted = last.Timestamp.ToDateTime().ToString("g");

                // update UI on dispatcher (timer handlers run on dispatcher, but keep this for safety)
                _uiDispatcher.TryEnqueue(() => GlucoseLevelText.Text = valueFormatted);
                _uiDispatcher.TryEnqueue(() => TimestampText.Text = timestampFormatted);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ManagedClient load failed: {ex}");
                _uiDispatcher.TryEnqueue(() => GlucoseLevelText.Text = "Error loading value");
            }
            finally
            {
                _isUpdating = false;
            }
        }
    }
}
