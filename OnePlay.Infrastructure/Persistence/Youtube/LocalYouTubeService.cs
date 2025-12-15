using Google.Apis.YouTube.v3.Data;
using IF.Lastfm.Core.Objects;
using MediatR;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Application.YoutubeDL.DTOs;
using OnePlay.Domain.Models;
using OnePlay.Domain.Models.YouTube;
using OnePlay.Domain.Stores;
using OnePlay.Infrastructure.Persistence.LastFm;
using OnePlay.Infrastructure.Persistence.Stores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OnePlay.Infrastructure.Persistence.Youtube
{
    public class LocalYouTubeService : IYouTubeService
    {
        private readonly YoutubeDLService _youtubeDLService;
        private readonly YouTubeSearchService _youTubeSearchService;
        private LastFMService _lastFmService;
        private readonly ISongRepository _songRepository;
        public LocalYouTubeService(LastFMService lastFMService, YouTubeSearchService youTubeSearchService, YoutubeDLService youtubeDLService, ISongRepository songRepository)
        {
            _lastFmService = lastFMService;
            _youtubeDLService = youtubeDLService;
            _youTubeSearchService = youTubeSearchService;
            _songRepository = songRepository;
        }
        public async Task<PlayList> GetPlayListWithYouTubeTracks(string query)
        {
            var lastFMAlbum = await _lastFmService.GetAlbumByName(query);
            var playList = new PlayList(lastFMAlbum.Name, lastFMAlbum.ArtistName);
            foreach (var t in lastFMAlbum.Tracks)
            {
                var lt = await getYouTubeSongByLastTrack(t);
                playList.Songs.Add(new PlaylistSong() {YouTubeId = lt.YouTubeId, Name = lt.Name, LastFMMbId=lt.LastFMMbId, localId=new Guid(), AlbumName=lastFMAlbum.Name, AuthorName=lastFMAlbum.ArtistName,Type=Domain.Interfaces.SongType.Youtube, SpotifyId="" });
            }
            return playList;
        } 
        public async Task<YoutubeSongDto> GetYouTubeSongByQuery(string query, bool needToLoadStream = false,bool isSafary = false)
        {
            var lastFMTrack = await _lastFmService.GetTrackByName(query);
            var localSong = await _songRepository.getByArtistNameAndName(lastFMTrack.ArtistName, lastFMTrack.Name);
            if (localSong!=null)
            {
                localSong.Stream = await _youtubeDLService.GetStreamUrl($"https://www.youtube.com/watch?v={localSong.YouTubeId}", isSafary);
                return new YoutubeSongDto
                {
                    Name = localSong.Name,
                    Type = localSong.Type,
                    Stream = localSong.Stream,
                    AuthorName = localSong.AuthorName,
                    AlbumName = localSong.AlbumName,
                    LastFMMbId = localSong.LastFMMbId,
                    YouTubeId = localSong.YouTubeId,
                    ImageSet =new LastFmImageSet(localSong.ImageSet)
                };
            }
            lastFMTrack = await _lastFmService.GetDetailedTrackByArtistAndName(lastFMTrack.ArtistName, lastFMTrack.Name);
            var youtubeSong = await getYouTubeSongByLastTrack(lastFMTrack, needToLoadStream);
           await _songRepository.Create(youtubeSong);
            return new YoutubeSongDto
            {
                Name = youtubeSong.Name,
                Type = youtubeSong.Type,
                Stream = youtubeSong.Stream,
                AuthorName = youtubeSong.AuthorName,
                AlbumName = youtubeSong.AlbumName,
                LastFMMbId = youtubeSong.LastFMMbId,
                YouTubeId = youtubeSong.YouTubeId, 
               ImageSet = new LastFmImageSet(youtubeSong.ImageSet)
            };
        }
        public async Task<List<YoutubeSongDto>> GetYouTubeListOfSongsByQuery(string query, int size)
        {
            var lastFMTracks = await GetListOfLastFfTracks(query);
            var result = new List<YoutubeSongDto>();
            
            foreach (var track in lastFMTracks.Where(x => !string.IsNullOrEmpty(x.Mbid)))
            {
                try
                {
                    var song = await GetYouTubeSongByName(track.ArtistName, track.Name);
                    result.Add(song);
                }
                catch (Exception ex)
                {
                    // Логируем ошибку, но продолжаем обработку остальных треков
                    Console.WriteLine($"Error processing track {track.ArtistName} - {track.Name}: {ex.Message}");
                }
            }
            
            return result;
        }
        public async Task<YoutubeSongDto> GetYouTubeSongByLastFMMbId(string mbId)
        {
            try
            {
                var lastFMTrack = await _lastFmService.GetTrackById(mbId);

                var youtubeSong = await getYouTubeSongByLastTrack(lastFMTrack, true);
                return new YoutubeSongDto
                {
                    Name = youtubeSong.Name,
                    Type = youtubeSong.Type,
                    Stream = youtubeSong.Stream,
                    AuthorName = youtubeSong.AuthorName,
                    AlbumName = youtubeSong.AlbumName,
                    LastFMMbId = youtubeSong.LastFMMbId,
                    YouTubeId = youtubeSong.YouTubeId,
                    ImageSet = new LastFmImageSet(youtubeSong.ImageSet)
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error getting YouTube song by LastFM MBID: " + ex.Message);
            }
        }
        public async Task<YoutubeSongDto> GetYouTubeSongByName(string artist, string trackName)
        {
            try
            {
                var lastFMTrack = await _lastFmService.GetTrackByArtistAndName(artist,trackName);
                var localSong = await _songRepository.getByArtistNameAndName(lastFMTrack.ArtistName, lastFMTrack.Name);
                if (localSong != null)
                {
                    return new YoutubeSongDto
                    {
                        Name = localSong.Name,
                        Type = localSong.Type,
                        Stream = localSong.Stream,
                        AuthorName = localSong.AuthorName,
                        AlbumName = localSong.AlbumName,
                        LastFMMbId = localSong.LastFMMbId,
                        YouTubeId = localSong.YouTubeId,
                        ImageSet = new LastFmImageSet(localSong.ImageSet)
                    };
                }
        
                lastFMTrack = await _lastFmService.GetDetailedTrackByArtistAndName(lastFMTrack.ArtistName, lastFMTrack.Name);
                var youtubeSong = await getYouTubeSongByLastTrack(lastFMTrack, true);
        
                // Дополнительная проверка на существование по YouTubeId перед созданием
                var existingByYouTubeId = await _songRepository.getByYouTubeId(youtubeSong.YouTubeId);
                if (existingByYouTubeId != null)
                {
                    // Если песня уже существует, возвращаем её
                    existingByYouTubeId.Stream = youtubeSong.Stream;
                    return new YoutubeSongDto
                    {
                        Name = existingByYouTubeId.Name,
                        Type = existingByYouTubeId.Type,
                        Stream = existingByYouTubeId.Stream,
                        AuthorName = existingByYouTubeId.AuthorName,
                        AlbumName = existingByYouTubeId.AlbumName,
                        LastFMMbId = existingByYouTubeId.LastFMMbId,
                        YouTubeId = existingByYouTubeId.YouTubeId,
                        ImageSet = new LastFmImageSet(existingByYouTubeId.ImageSet)
                    };
                }
        
                await _songRepository.Create(youtubeSong);
                return new YoutubeSongDto
                {
                    Name = youtubeSong.Name,
                    Type = youtubeSong.Type,
                    Stream = youtubeSong.Stream,
                    AuthorName = youtubeSong.AuthorName,
                    AlbumName = youtubeSong.AlbumName,
                    LastFMMbId = youtubeSong.LastFMMbId,
                    YouTubeId = youtubeSong.YouTubeId,
                    ImageSet = new LastFmImageSet(youtubeSong.ImageSet)
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting YouTube song by artist '{artist}' and track '{trackName}': {ex.Message}", ex);
            }
        }

        public async Task<YoutubeSongDto> GetYoutubeSongByYouTubeId(string id, bool isSafary=false, bool needStream = true)
        {
            var youtubevideo = await _youtubeDLService.SearchVideoById(id); // _youTubeSearchService.SearchVideoById(id);
            var streamPath = needStream ? await _youtubeDLService.GetStreamUrl(youtubevideo.Url, isSafary):"";
            return new YoutubeSongDto() { Stream = streamPath, Name= youtubevideo.Title, YouTubeId=id };
        }
        public async Task<List<LastTrackDto>> GetListOfLastFfTracks(string query)
        {
            var tracks = await _lastFmService.GetTracksByName(query);
            return tracks.Select(x => new LastTrackDto
            {
                Name = x.Name,
                ArtistName = x.ArtistName,
                Mbid = x.Mbid,
            }).ToList();
        }
        private async Task<YoutubeSong> getYouTubeSongByLastTrack(LastTrack lastFMTrack, bool needToLoadStream = false, bool isSafary = false)
        {
            var youtubeVideos = await _youtubeDLService.SearchVideosAsync($"{lastFMTrack.ArtistName} - {lastFMTrack.Name}");  //_youTubeSearchService.SearchVideosAsync($"{lastFMTrack.ArtistName} - {lastFMTrack.Name}");
            if (youtubeVideos.Count == 0)
                throw new Exception("Can't find any video with query: " + $"{lastFMTrack.ArtistName} - {lastFMTrack.Name}");
            
            var streamPath = needToLoadStream ? await _youtubeDLService.GetStreamUrl(youtubeVideos.FirstOrDefault().Url, isSafary) : "";
            
            // ПОПРОБУЙТЕ ПОЛУЧИТЬ ИЗОБРАЖЕНИЕ АЛЬБОМА, ЕСЛИ У ТРЕКА НЕТ
            LastFmImageSet imageSet = null;
            if (lastFMTrack.Images != null && lastFMTrack.Images.Large != null)
            {
                imageSet = new LastFmImageSet()
                {
                    Small = lastFMTrack.Images.Small,
                    ExtraLarge = lastFMTrack.Images.ExtraLarge,
                    Large = lastFMTrack.Images.Large,
                    Medium = lastFMTrack.Images.Medium,
                    Mega = lastFMTrack.Images.Mega
                };
            }
            else if (!string.IsNullOrEmpty(lastFMTrack.AlbumName) && !string.IsNullOrEmpty(lastFMTrack.ArtistName))
            {
                // Получаем изображение альбома
                try
                {
                    var albumInfo = await _lastFmService.GetAlbumByName($"{lastFMTrack.ArtistName} - {lastFMTrack.AlbumName}");
                    if (albumInfo.Images != null)
                    {
                        imageSet = new LastFmImageSet()
                        {
                            Small = albumInfo.Images.Small,
                            ExtraLarge = albumInfo.Images.ExtraLarge,
                            Large = albumInfo.Images.Large,
                            Medium = albumInfo.Images.Medium,
                            Mega = albumInfo.Images.Mega
                        };
                    }
                }
                catch { /* игнорируем ошибки получения альбома */ }
            }
            
            return new YoutubeSong()
            {
                AlbumName = lastFMTrack.AlbumName ?? "",
                AuthorName = lastFMTrack.ArtistName ?? "Без Имени",
                Name = lastFMTrack.Name ?? "Без Названия",
                Stream = streamPath,
                LastFMMbId = lastFMTrack.Mbid ?? "",
                YouTubeId = youtubeVideos.FirstOrDefault().VideoId,
                LastFmImageSet = imageSet
            };
        }
    }
}
