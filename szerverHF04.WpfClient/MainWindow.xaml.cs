using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Win32;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace szerverHF04.WpfClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private HubConnection _connection;
        OpenFileDialog ofd;
        public MainWindow()
        {
            InitializeComponent();

            _connection = new HubConnectionBuilder()
                .WithUrl("https://localhost:7286/imageHub")
                .WithAutomaticReconnect()
                .Build();


            _connection.StartAsync().GetAwaiter().GetResult();

            _connection.On<byte[]>("ReceiveImage", (imageData) =>
            {
                Dispatcher.Invoke(() =>
                {
                    using var ms = new MemoryStream(imageData);
                    var bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.StreamSource = ms;
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.EndInit();

                    imgPicture.Source = bmp;
                });
            });

            _connection.On<int>("Progress", (progress) =>
            {
                Dispatcher.Invoke(() =>
                {
                    imgPogressbar.Value = progress;
                });
            });


        }

        private void Import_Image(object sender, RoutedEventArgs e)
        {
            ofd = new OpenFileDialog();
            ofd.Filter = "Image files|*.bmp;*.jpg;*.png";
            ofd.FilterIndex = 1;
            if (ofd.ShowDialog() == true)
            {
                imgPicture.Source = new BitmapImage(new Uri(ofd.FileName));
            }
        }

        private async void Greyscale(object sender, RoutedEventArgs e)
        {
            if (_connection.State == HubConnectionState.Connected)
            {
                var imgBytes = await File.ReadAllBytesAsync(ofd.FileName);
                
                await _connection.InvokeAsync("SendImage", imgBytes);
            }
            else
            {
                MessageBox.Show("Nincs kapcsolat a szerverrel");
            }
        }
    }
}