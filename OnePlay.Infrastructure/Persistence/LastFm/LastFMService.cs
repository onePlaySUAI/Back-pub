using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IF.Lastfm.Core.Api;
using IF.Lastfm.Core.Objects;
using Microsoft.Extensions.Options;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Infrastructure.Option;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OnePlay.Infrastructure.Persistence.LastFm
{
    public class LastFMService
    {
        private readonly LastfmClient lastfmClient;
        
        public LastFMService(IOptions<LastFMOptions> options) 
        {
            var settings = options?.Value ?? throw new ArgumentNullException(nameof(options));

            if (string.IsNullOrWhiteSpace(settings.ApiKey))
                throw new ArgumentException("ApiKey must be configured", nameof(settings.ApiKey));

            if (string.IsNullOrWhiteSpace(settings.ApiSecret))
                throw new ArgumentException("ApiSecret must be configured", nameof(settings.ApiSecret));

            lastfmClient = new LastfmClient(settings.ApiKey, settings.ApiSecret);
        }

        // ===== ОБЫЧНЫЕ МЕТОДЫ (без дополнительных запросов) =====

        /// <summary>
        /// Получить трек по запросу (базовая информация)
        /// </summary>
        public async Task<LastTrack> GetTrackByName(string query)
        {
            var response = await lastfmClient.Track.SearchAsync(query, 1, 1);
            
            if (response.Success && response.Content.Any())
                return response.Content.First();
            
            throw new Exception($"Can't find track with query: {query}");
        }

        /// <summary>
        /// Получить трек по имени артиста и названию (базовая информация)
        /// </summary>
        public async Task<LastTrack> GetTrackByArtistAndName(string artistName, string trackName)
        {
            if (string.IsNullOrWhiteSpace(artistName))
                throw new ArgumentException("Artist name cannot be null or empty", nameof(artistName));
            
            if (string.IsNullOrWhiteSpace(trackName))
                throw new ArgumentException("Track name cannot be null or empty", nameof(trackName));

            var searchQuery = $"{artistName} {trackName}";
            var response = await lastfmClient.Track.SearchAsync(searchQuery, 1, 1);
            
            if (response.Success)
                return response.Content.First();
            
            throw new Exception($"Can't find track '{trackName}' by artist '{artistName}'. Status: {response.Status}");
        }

        /// <summary>
        /// Поиск треков по артисту и названию (базовая информация)
        /// </summary>
        public async Task<List<LastTrack>> SearchTracksByArtistAndName(string artistName, string trackName, int size = 10)
        {
            if (string.IsNullOrWhiteSpace(artistName))
                throw new ArgumentException("Artist name cannot be null or empty", nameof(artistName));

            if (string.IsNullOrWhiteSpace(trackName))
                throw new ArgumentException("Track name cannot be null or empty", nameof(trackName));

            var searchQuery = $"{artistName} {trackName}";
            var response = await lastfmClient.Track.SearchAsync(searchQuery, 1, size);

            if (response.Success && response.Content.Any())
            {
                var filteredTracks = response.Content
                    .Where(t => t.ArtistName?.Contains(artistName, StringComparison.OrdinalIgnoreCase) == true)
                    .Take(size)
                    .ToList();

                return filteredTracks;
            }

            throw new Exception($"Can't find tracks for artist '{artistName}' and track name '{trackName}'");
        }

        /// <summary>
        /// Получить список треков по запросу (базовая информация)
        /// </summary>
        public async Task<List<LastTrack>> GetTracksByName(string query, int size = 10)
        {
            var response = await lastfmClient.Track.SearchAsync(query, 1, size);
            
            if (response.Success && response.Content.Any())
                return response.Content.Take(size).ToList();
            
            throw new Exception($"Can't find track with query: {query}");
        }

        // ===== ДЕТАЛЬНЫЕ МЕТОДЫ (С ДОПОЛНИТЕЛЬНЫМИ ЗАПРОСАМИ ДЛЯ ПОЛНОЙ ИНФОРМАЦИИ) =====

        /// <summary>
        /// Получить трек по запросу (полная информация)
        /// </summary>
        public async Task<LastTrack> GetDetailedTrackByName(string query)
        {
            var track = await GetTrackByName(query);

            // Дополнительный запрос для получения полной информации
            if (!string.IsNullOrEmpty(track.Mbid))
            {
                var detailedTrack = await lastfmClient.Track.GetInfoByMbidAsync(track.Mbid);
                if (detailedTrack.Success)
                    return detailedTrack.Content;
            }
            else if (!string.IsNullOrEmpty(track.Name) && !string.IsNullOrEmpty(track.ArtistName))
            {
                var detailedTrack = await lastfmClient.Track.GetInfoAsync(track.Name, track.ArtistName);
                if (detailedTrack.Success)
                    return detailedTrack.Content;
            }

            return track;
        }

        /// <summary>
        /// Получить трек по имени артиста и названию (полная информация)
        /// </summary>
        public async Task<LastTrack> GetDetailedTrackByArtistAndName(string artistName, string trackName)
        {
            if (string.IsNullOrWhiteSpace(artistName))
                throw new ArgumentException("Artist name cannot be null or empty", nameof(artistName));

            if (string.IsNullOrWhiteSpace(trackName))
                throw new ArgumentException("Track name cannot be null or empty", nameof(trackName));

            // GetInfoAsync уже возвращает детальную информацию
            var response = await lastfmClient.Track.GetInfoAsync(trackName, artistName);

            if (response.Success)
                return response.Content;

            throw new Exception($"Can't find track '{trackName}' by artist '{artistName}'. Status: {response.Status}");
        }

        /// <summary>
        /// Поиск треков с детальной информацией по артисту и названию
        /// </summary>
        public async Task<List<LastTrack>> SearchDetailedTracksByArtistAndName(string artistName, string trackName, int size = 10)
        {
            if (string.IsNullOrWhiteSpace(artistName))
                throw new ArgumentException("Artist name cannot be null or empty", nameof(artistName));
            
            if (string.IsNullOrWhiteSpace(trackName))
                throw new ArgumentException("Track name cannot be null or empty", nameof(trackName));

            var searchQuery = $"{artistName} {trackName}";
            var response = await lastfmClient.Track.SearchAsync(searchQuery, 1, size);
            
            if (response.Success && response.Content.Any())
            {
                var enrichedTracks = new List<LastTrack>();
                
                var filteredTracks = response.Content
                    .Where(t => t.ArtistName?.Contains(artistName, StringComparison.OrdinalIgnoreCase) == true)
                    .Take(size);
                
                foreach (var track in filteredTracks)
                {
                    try
                    {
                        // Получаем детальную информацию о треке
                        var detailed = await lastfmClient.Track.GetInfoAsync(track.Name, track.ArtistName);
                        enrichedTracks.Add(detailed.Success ? detailed.Content : track);
                    }
                    catch
                    {
                        enrichedTracks.Add(track);
                    }
                }
                
                return enrichedTracks;
            }
            
            throw new Exception($"Can't find tracks for artist '{artistName}' and track name '{trackName}'");
        }

        /// <summary>
        /// Получить детальный список треков по запросу
        /// </summary>
        public async Task<List<LastTrack>> GetDetailedTracksByName(string query, int size = 10)
        {
            var response = await lastfmClient.Track.SearchAsync(query, 1, size);
            
            if (response.Success && response.Content.Any())
            {
                var enrichedTracks = new List<LastTrack>();
                
                foreach (var track in response.Content.Take(size))
                {
                    try
                    {
                        // Обогащаем каждый трек детальной информацией
                        if (!string.IsNullOrEmpty(track.Mbid))
                        {
                            var detailed = await lastfmClient.Track.GetInfoByMbidAsync(track.Mbid);
                            enrichedTracks.Add(detailed.Success ? detailed.Content : track);
                        }
                        else if (!string.IsNullOrEmpty(track.Name) && !string.IsNullOrEmpty(track.ArtistName))
                        {
                            var detailed = await lastfmClient.Track.GetInfoAsync(track.Name, track.ArtistName);
                            enrichedTracks.Add(detailed.Success ? detailed.Content : track);
                        }
                        else
                        {
                            enrichedTracks.Add(track);
                        }
                    }
                    catch
                    {
                        enrichedTracks.Add(track);
                    }
                }
                
                return enrichedTracks;
            }
            
            throw new Exception($"Can't find track with query: {query}");
        }

        // ===== МЕТОДЫ ДЛЯ АЛЬБОМОВ И MBID =====

        /// <summary>
        /// Получить детальную информацию об альбоме по запросу
        /// </summary>
        public async Task<LastAlbum> GetAlbumByName(string query)
        {
            var response = await lastfmClient.Album.SearchAsync(query);
            
            if (response.Success && response.Content.Any())
            {
                var album = response.Content.First();
                
                // Получаем полную информацию об альбоме
                if (!string.IsNullOrEmpty(album.ArtistName) && !string.IsNullOrEmpty(album.Name))
                {
                    var detailedAlbum = await lastfmClient.Album.GetInfoAsync(album.ArtistName, album.Name);
                    if (detailedAlbum.Success)
                        return detailedAlbum.Content;
                }
                
                return album;
            }
            
            throw new Exception($"Can't find album with query: {query}");
        }

        /// <summary>
        /// Получить детальную информацию о треке по MBID
        /// </summary>
        public async Task<LastTrack> GetTrackById(string mbid)
        {
            if (string.IsNullOrWhiteSpace(mbid))
                throw new ArgumentException("MBID cannot be null or empty", nameof(mbid));

            var response = await lastfmClient.Track.GetInfoByMbidAsync(mbid);
            
            if (response.Success)
                return response.Content;
            
            throw new Exception($"Failed to retrieve track by MBID '{mbid}'. Status: {response.Status}");
        }
    }
}
