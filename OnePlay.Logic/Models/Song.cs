using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnePlay.Domain.Interfaces;

namespace OnePlay.Domain.Models
{
    /// <summary>
    /// Песня полученная с помощью YoutubeDL
    /// </summary>
    public class YoutubeSong : ISong
    {
        public string Name { get; set; } = "Без Названия";
        public SongType Type { get; set; } = SongType.Youtube;
        [NotMapped]
        public required string Stream { get; set; } =".";
        public string AuthorName { get; set; } = "Без Имени";
        public string AlbumName { get; set; } = "";
        public string LastFMMbId { get; set; } = "";
        public required string YouTubeId { get; set; } = "";
        [NotMapped]
        public LastFmImageSet LastFmImageSet { get; set; }
        public ImageSet ImageSet { get; set; }

    }
    public class LastFmImageSet
    {
        // Максимальная длина URI в .NET (приблизительно 65520 символов)
        private const int MaxUriLength = 65000;

        public Uri Small { get; set; }
        public Uri Medium { get; set; }
        public Uri Large { get; set; }
        public Uri ExtraLarge { get; set; }
        public Uri Mega { get; set; }

        public LastFmImageSet(ImageSet imageSet)
        {
            if (imageSet != null)
            {
                this.Small = TryCreateUri(imageSet.SmallImageUri);
                this.Medium = TryCreateUri(imageSet.MediumImageUri);
                this.Large = TryCreateUri(imageSet.LargeImageUri);
                this.ExtraLarge = TryCreateUri(imageSet.ExtraLargeImageUri);
                this.Mega = TryCreateUri(imageSet.MegaImageUri);
            }
        }

        public LastFmImageSet()
        {
        }

        private static Uri? TryCreateUri(string? uriString)
        {
            if (string.IsNullOrEmpty(uriString))
                return null;

            if (uriString.Length > MaxUriLength)
                return null;

            try
            {
                return new Uri(uriString);
            }
            catch (UriFormatException)
            {
                return null;
            }
        }
    }

    public class ImageSet
    {
        public byte[]? SmallImage { get; set; }
        public byte[]? MediumImage { get; set; }
        public byte[]? LargeImage { get; set; }
        public byte[]? ExtraLargeImage { get; set; }
        public byte[]? MegaImage { get; set; }

        public string? ContentType { get; set; } // например, "image/jpeg"

        // Методы для получения Data URI
        [NotMapped]
        public string? SmallImageUri => GetDataUri(SmallImage);
        
        [NotMapped]
        public string? MediumImageUri => GetDataUri(MediumImage);
        
        [NotMapped]
        public string? LargeImageUri => GetDataUri(LargeImage);
        
        [NotMapped]
        public string? ExtraLargeImageUri => GetDataUri(ExtraLargeImage);
        
        [NotMapped]
        public string? MegaImageUri => GetDataUri(MegaImage);

        private string? GetDataUri(byte[]? imageData)
        {
            if (imageData == null || imageData.Length == 0)
                return null;
            
            var base64 = Convert.ToBase64String(imageData);
            var contentType = ContentType ?? "image/jpeg";
            return $"data:{contentType};base64,{base64}";
        }
    }
    // реализовать позже пока не знаю как
    //public class SpotifySong : ISong

    public class PlaylistSong 
    {
        public int PlayListId { get; set; }
        public PlayList PlayList { get; set; } = null!;
        public SongType Type { get; set; }
        public string LastFMMbId { get; set; } = "";
        public string YouTubeId { get; set; } = "";
        public string SpotifyId { get; set; } = "";
        public string Name { get; set; } = "Без Названия";
        public string AuthorName { get; set; } = "Без Имени";
        public string AlbumName { get; set; } = "";
        public Guid localId { get; set; }
    }

}
