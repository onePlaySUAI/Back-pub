using OnePlay.Domain.Models;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace OnePlay.Infrastructure.Persistence.Service
{
    public class ImageDownloadService
    {
        private readonly HttpClient _httpClient;

        public ImageDownloadService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ImageSet?> DownloadImagesFromLastFmSet(LastFmImageSet? lastFmImageSet)
        {
            if (lastFmImageSet == null)
                return null;

            var imageSet = new ImageSet();

            try
            {
                if (lastFmImageSet.Small != null)
                    imageSet.SmallImage = await DownloadImageAsync(lastFmImageSet.Small);

                if (lastFmImageSet.Medium != null)
                    imageSet.MediumImage = await DownloadImageAsync(lastFmImageSet.Medium);

                if (lastFmImageSet.Large != null)
                    imageSet.LargeImage = await DownloadImageAsync(lastFmImageSet.Large);

                if (lastFmImageSet.ExtraLarge != null)
                    imageSet.ExtraLargeImage = await DownloadImageAsync(lastFmImageSet.ExtraLarge);

                if (lastFmImageSet.Mega != null)
                    imageSet.MegaImage = await DownloadImageAsync(lastFmImageSet.Mega);

                // Определяем Content-Type (обычно JPEG для Last.fm)
                imageSet.ContentType = "image/jpeg";

                return imageSet;
            }
            catch (Exception ex)
            {
                // Логируем ошибку, но не падаем
                Console.WriteLine($"Error downloading images: {ex.Message}");
                return null;
            }
        }

        private async Task<byte[]?> DownloadImageAsync(Uri imageUri)
        {
            if (imageUri == null)
                return null;

            try
            {
                var response = await _httpClient.GetAsync(imageUri);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsByteArrayAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to download image from {imageUri}: {ex.Message}");
            }

            return null;
        }
    }
}