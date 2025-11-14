using Glimmer.Models;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Windows.Graphics;

namespace Glimmer
{
    public sealed partial class MainWindow : Window
    {
        private readonly MainWindowViewModel _viewModel;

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

            // Create ViewModel and set as DataContext on the root Grid
            _viewModel = new MainWindowViewModel("danish.mujeeb@gmail.com", "Brickelk19!");
            RootGrid.DataContext = _viewModel;

            this.Closed += MainWindow_Closed;
        }

        private void MainWindow_Closed(object? sender, WindowEventArgs args)
        {
            _viewModel.Cleanup();
        }
    }
}
