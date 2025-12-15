using OnePlay.Domain.Interfaces;
using OnePlay.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.YoutubeDL.DTOs
{
    public class YoutubeSongDto
    {
        public string Name { get; set; } = "Без Названия";
        public SongType Type { get; set; } = SongType.Youtube;
        public required string Stream { get; set; }
        public string AuthorName { get; set; } = "Без Имени";
        public string AlbumName { get; set; } = "";
        public string LastFMMbId { get; set; } = "";
        public string YouTubeId { get; set; } = "";
        public LastFmImageSet? ImageSet { get; set; }
        public YoutubeSongDto(YoutubeSong youtubeSong)
        {
            Name = youtubeSong.Name;
            youtubeSong.Stream = youtubeSong.Stream;
            AuthorName = youtubeSong.AuthorName;
            AlbumName = youtubeSong.AlbumName;
            youtubeSong.LastFMMbId = youtubeSong.LastFMMbId;
            YouTubeId = youtubeSong.YouTubeId;
            ImageSet = youtubeSong.LastFmImageSet;
        }

        public YoutubeSongDto()
        {
        }
    }
}
