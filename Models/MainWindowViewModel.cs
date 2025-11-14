using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Glimmer.Services;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Media;

namespace Glimmer.Models
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly ManagedClient _managedClient;
        private readonly DispatcherQueue _uiDispatcher;
        private DispatcherQueueTimer? _timer;
        private bool _isUpdating;

        private string _glucoseLevel = "000";
        private string _timestamp = "";
        private Brush _bloodDropBrush = new SolidColorBrush(Windows.UI.Color.FromArgb(255, 255, 0, 0)); // Red

        public string GlucoseLevel
        {
            get => _glucoseLevel;
            set { _glucoseLevel = value; OnPropertyChanged(); }
        }

        public string Timestamp
        {
            get => _timestamp;
            set { _timestamp = value; OnPropertyChanged(); }
        }

        public Brush BloodDropBrush
        {
            get => _bloodDropBrush;
            set { _bloodDropBrush = value; OnPropertyChanged(); }
        }

        public MainWindowViewModel(string email, string password)
        {
            _managedClient = new ManagedClient(email, password);
            _uiDispatcher = DispatcherQueue.GetForCurrentThread()
                ?? throw new InvalidOperationException("No UI dispatcher available");

            InitializeTimer();
        }

        private void InitializeTimer()
        {
            _timer = _uiDispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromMinutes(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();

            // Load immediately
            _ = LoadAndShowGlucoseAsync();
        }

        private async void Timer_Tick(object? sender, object? args)
        {
            await LoadAndShowGlucoseAsync().ConfigureAwait(false);
        }

        private async Task LoadAndShowGlucoseAsync()
        {
            if (_isUpdating) return;
            _isUpdating = true;

            try
            {
                var last = await _managedClient.GetLastValueAsync();

                GlucoseLevel = $"{last.Value}";
                Timestamp = last.Timestamp.ToDateTime().ToString("g");
                BloodDropBrush = GetBrushForColor(last.Color);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ManagedClient load failed: {ex}");
                GlucoseLevel = "Error";
                Timestamp = "Loading failed";
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private Brush GetBrushForColor(string color)
        {
            // Map the Color property from BloodGlucoseReading to brush colors
            return color switch
            {
                "green" => new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 128, 0)),      // Green - Normal
                "yellow" => new SolidColorBrush(Windows.UI.Color.FromArgb(255, 255, 255, 0)),   // Yellow - Caution
                "orange" => new SolidColorBrush(Windows.UI.Color.FromArgb(255, 255, 165, 0)),   // Orange - Warning
                "red" => new SolidColorBrush(Windows.UI.Color.FromArgb(255, 255, 0, 0)),        // Red - High
                _ => new SolidColorBrush(Windows.UI.Color.FromArgb(255, 128, 128, 128))         // Gray - Unknown
            };
        }

        public void Cleanup()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Tick -= Timer_Tick;
                _timer = null;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
