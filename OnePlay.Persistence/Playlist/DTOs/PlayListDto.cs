using OnePlay.Domain.Interfaces;
using OnePlay.Domain.Models;
using OnePlay.Domain.Models.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Playlist.DTOs
{
    public class PlayListDto
    {
        public List<PlaylistSongDto> Songs { get; set; } = new();
        public Guid PublicId { get; set; }
        public int? UserId { get; set; }
        public string? Name { get; set; }
        public string? AuthorName { get; set; }
        
        // Параметрless конструктор для десериализации
        public PlayListDto() { }
        
        public PlayListDto(PlayList p) {
            PublicId = p.PublicId;
            UserId = p.UserId;
            Name = p.Name;
            AuthorName = p.AuthorName;
            Songs = p.Songs.Select(s=> new PlaylistSongDto(s)).ToList();
        }
    }

    public class PlaylistSongDto
    {
        public SongType Type { get; set; }
        public string LastFMMbId { get; set; } = "";
        public string YouTubeId { get; set; } = "";
        public string SpotifyId { get; set; } = "";
        
        // Параметрless конструктор для десериализации
        public PlaylistSongDto() { }
        
        public PlaylistSongDto(PlaylistSong s)
        {
            Type = s.Type;
            LastFMMbId= s.LastFMMbId;
            YouTubeId= s.YouTubeId;
            SpotifyId= s.SpotifyId;
        }
    }

    public class PlayListWithFullSongsDto
    {
        public List<PlaylistSongWithNamesDto> Songs { get; set; } = new();
        public int Id { get; set; }
        public int Count { get; set; }
        public Guid PublicId { get; set; }
        public int? UserId { get; set; }
        public string? Name { get; set; }
        public string? AuthorName { get; set; }
        
        // Параметрless конструктор для десериализации
        public PlayListWithFullSongsDto() { }
        
        public PlayListWithFullSongsDto(PlayList p)
        {
            Id = p.Id;
            Count = p.Count;
            PublicId = p.PublicId;
            UserId = p.UserId;
            Name = p.Name;
            AuthorName = p.AuthorName;
            Songs = p.Songs.Select(s=> new PlaylistSongWithNamesDto(s)).ToList();
        }
    }
    public class PlaylistSongWithNamesDto
    {
        public int PlayListId { get; set; }
        public SongType Type { get; set; }
        public string LastFMMbId { get; set; } = "";
        public string YouTubeId { get; set; } = "";
        public string SpotifyId { get; set; } = "";
        public string Name { get; set; } = "Без Названия";
        public string AuthorName { get; set; } = "Без Имени";
        public string AlbumName { get; set; } = "";
        public Guid localId { get; set; }
        public PlaylistSongWithNamesDto(PlaylistSong s)
        {
            PlayListId = s.PlayListId;
            Type = s.Type;
            LastFMMbId = s.LastFMMbId;
            YouTubeId = s.YouTubeId;
            SpotifyId = s.SpotifyId;
            Name = s.Name;
            AuthorName = s.AuthorName;
            AlbumName = s.AlbumName;
            localId = s.localId;
        }
    }
}
