using Microsoft.EntityFrameworkCore;
using OnePlay.Domain.Interfaces;
using OnePlay.Domain.Models;
using OnePlay.Domain.Stores;
using OnePlay.Infrastructure.Persistence.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Infrastructure.Persistence.Stores
{
    public class SongRepository : ISongRepository
    {
        private readonly DataBaseContext _context;
        private readonly ImageDownloadService _imageDownloadService;

        public SongRepository(DataBaseContext context, ImageDownloadService imageDownloadService)
        {
            _context = context;
            _imageDownloadService = imageDownloadService;
        }

        public async Task<YoutubeSong> Create(YoutubeSong song)
        {
            if (song == null || song.YouTubeId == null || song.YouTubeId == "")
            {
                throw new ArgumentNullException(nameof(song));
            }
            
            var existing = await getByYouTubeId(song.YouTubeId);
            if (existing != null)
            {
                throw new Exception("Song with this YouTubeId already exists");
            }

            // Скачиваем изображения из LastFmImageSet в ImageSet
            if (song.LastFmImageSet != null && song.ImageSet == null)
            {
                song.ImageSet = await _imageDownloadService.DownloadImagesFromLastFmSet(song.LastFmImageSet);
            }

            _context.YoutubeSongs.Add(song);
            await _context.SaveChangesAsync();
            return song;
        }

        public Task Delete(string YouTubeId)
        {
            throw new NotImplementedException();
        }

        public async Task<YoutubeSong> getByYouTubeId(string YouTubeId)
        {
            return await _context.YoutubeSongs.FirstOrDefaultAsync(s => s.YouTubeId == YouTubeId);
        }
        public async Task<YoutubeSong> getByArtistNameAndName(string artistName, string name)
        {
            return await _context.YoutubeSongs.FirstOrDefaultAsync(s => s.AuthorName==artistName && s.Name==name);
        }
    }
}
