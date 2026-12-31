using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Navigation;

namespace WandEnhancer.Impulse
{
    public partial class DownloadWindow : Window
    {
        private CancellationTokenSource _download;
        private bool _closing;

        public DownloadWindow()
        {
            InitializeComponent();
            VersionLabel.Text = GetType().Assembly.GetName().Version.ToString();
            SourceLabel.Text = ImpulseDownload.Source;
            SourceLink.NavigateUri = new Uri("https://" + ImpulseDownload.Source);
        }

        private void DragWindow(object sender, MouseButtonEventArgs e) => DragMove();
        private void MinimizeWindow(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
        private void CloseWindow(object sender, RoutedEventArgs e) => Close();

        private void OpenRepository(object sender, RequestNavigateEventArgs e)
        {
            e.Handled = true;
            try
            {
                Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true })?.Dispose();
            }
            catch (Win32Exception error)
            {
                MessageBox.Show(this, error.Message + Environment.NewLine + e.Uri, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void FitWorkArea(object sender, RoutedEventArgs e)
        {
            // CenterScreen can pick a secondary monitor; SystemParameters.WorkArea always describes the primary.
            var handle = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            var area = System.Windows.Forms.Screen.FromHandle(handle).WorkingArea;
            var dpi = VisualTreeHelper.GetDpi(this);
            MaxWidth = area.Width / dpi.DpiScaleX;
            MaxHeight = area.Height / dpi.DpiScaleY;
            if (ActualWidth > MaxWidth) Left = area.Left / dpi.DpiScaleX;
            if (ActualHeight > MaxHeight) Top = area.Top / dpi.DpiScaleY;
        }

        private async void Download(object sender, RoutedEventArgs e)
        {
            using (var client = new HttpClient())
                await DownloadAndLaunchAsync(client, AppDomain.CurrentDomain.BaseDirectory, Process.Start);
        }

        internal async Task DownloadAndLaunchAsync(HttpClient client, string directory, Func<ProcessStartInfo, Process> start)
        {
            DownloadButton.IsEnabled = false;
            DownloadButton.Content = FindResource("Checking");
            Status.Foreground = (Brush)FindResource("MutedForeground");
            Status.Text = (string)FindResource("Destination");
            var progress = new Progress<int>(percent =>
                DownloadButton.Content = $"{FindResource("Downloading")} {percent}%");

            string path = null;
            using (var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(10)))
            {
                _download = timeout;
                try
                {
                    path = await Task.Run(() => ImpulseDownload.DownloadAsync(client, directory, progress, timeout.Token));
                    if (_closing) return;
                    using (var process = start(new ProcessStartInfo(path) { WorkingDirectory = directory, UseShellExecute = true }))
                    {
                        if (process == null) throw new InvalidOperationException();
                    }
                    _closing = true;
                }
                catch (Exception error)
                {
                    var key = path != null ? "LaunchError" : error is InvalidDataException ? "InvalidArchive"
                        : error is UnauthorizedAccessException || error is IOException ? "FileError" : "NetworkError";
                    Status.Foreground = Brushes.LightSalmon;
                    Status.Text = string.Format((string)FindResource(key), Path.GetFileName(path));
                    DownloadButton.Content = FindResource("Retry");
                    DownloadButton.IsEnabled = true;
                }
                finally
                {
                    _download = null;
                    if (_closing) Close();
                }
            }
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if (_download != null)
            {
                e.Cancel = true;
                _closing = true;
                _download.Cancel();
            }
            base.OnClosing(e);
        }
    }
}
