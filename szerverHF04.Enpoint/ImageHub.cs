using Hangfire;
using Microsoft.AspNetCore.SignalR;
using System.Drawing;
using System.Drawing.Imaging;
using System.Security.Cryptography;
using static Hangfire.Storage.JobStorageFeatures;

namespace szerverHF04.Enpoint
{
    public class ImageHub : Hub
    {
        private readonly IHubContext<ImageHub> _hubContext;

        public ImageHub(IHubContext<ImageHub> hubContext)
        {
            _hubContext = hubContext;
        }
        public void SendImage(byte[] imageData)
        {
            string connectionId = Context.ConnectionId;
            BackgroundJob.Enqueue(() => GreyScale(connectionId, imageData));
        }

        public async Task GreyScale(string connectionId, byte[] imageData)
        {
            var grayBytes = ConvertToGrayscale(connectionId, imageData);
            await _hubContext.Clients.Client(connectionId)
            .SendAsync("ReceiveImage", grayBytes);
        }

        public byte[] ConvertToGrayscale(string connectionId, byte[] originalBytes)
        {
            using var inputStream = new MemoryStream(originalBytes);
            using var original = new Bitmap(inputStream);
            using var gray = new Bitmap(original.Width, original.Height);
            int sum = (original.Height * original.Width) - 2;
            float counter = 0.1f;
            int allSum = 0;
            
            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    var pixel = original.GetPixel(x, y);
                    int grayValue = (int)(pixel.R * 0.3 + pixel.G * 0.59 + pixel.B * 0.11);
                    var grayColor = Color.FromArgb(grayValue, grayValue, grayValue);
                    gray.SetPixel(x, y, grayColor);

                    if ((int)(sum * counter) == allSum)
                    {
                        _hubContext.Clients.Client(connectionId).SendAsync("Progress", (int)(counter * 100));
                        counter += 0.1f;
                        allSum++;
                    }
                    else
                    {
                        allSum++;
                    }
                }
            }

            using var outputStream = new MemoryStream();
            gray.Save(outputStream, ImageFormat.Png);
            return outputStream.ToArray();
        }
    }
}
