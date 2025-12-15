using Google.Apis.YouTube.v3.Data;
using Microsoft.EntityFrameworkCore;
using OnePlay.Domain.Models;
using OnePlay.Domain.Stores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Infrastructure.Persistence.Stores
{
    public class PlaylistRepository: IPlayListRepository
    {
        private readonly DataBaseContext _context;
        public PlaylistRepository(DataBaseContext context)
        {
            _context = context;
        }

        public async Task<PlayList> GetPlaylistById(int id)
        {
            var p = await _context.Playlists.FirstOrDefaultAsync(x => x.Id == id);
            return p;
        }

        public async Task<PlayList> AddSongsIntoPlayListById(int id, List<PlaylistSong> playlistSong)
        {
            var p = await _context.Playlists.FirstOrDefaultAsync(x => x.Id == id);
            if (playlistSong!=null)
            {
                p.Songs.AddRange(playlistSong);
            }
            await _context.SaveChangesAsync();
            return p;
        }

        public async Task<PlayList> RemoveSongsIntoPlayListById(int id, List<Guid> localIds)
        {
            var p = await _context.Playlists.FirstOrDefaultAsync(x => x.Id == id);
            var s = p.Songs.Where(song => localIds.Contains(song.localId)).ToList();
            if (s.Any())
            {
                foreach (var song in s)
                {
                    p.Songs.Remove(song);
                }
            }
            await _context.SaveChangesAsync();
            return p;
        }

        public async Task<PlayList> Create(PlayList playList)
        {
            if (playList == null)
                throw new ArgumentNullException();
            _context.Playlists.Add(playList);
            await _context.SaveChangesAsync();
            return playList;
        }

        public async Task<PlayList> UpdateName(int id, string name)
        {
            var playlist = await _context.Playlists.FirstOrDefaultAsync(x => x.Id == id);
            if (playlist == null)
                throw new ArgumentException($"Плейлист с id {id} не найден");

            // Используем метод для изменения имени, если свойство Name имеет только private set
            var nameProperty = typeof(PlayList).GetProperty("Name");
            if (nameProperty != null)
                nameProperty.SetValue(playlist, name);

            await _context.SaveChangesAsync();
            return playlist;
        }

        public async Task Delete(int id)
        {
            var playlist = await _context.Playlists.FirstOrDefaultAsync(x => x.Id == id);
            if (playlist == null)
                throw new ArgumentException($"Плейлист с id {id} не найден");
            
            _context.Playlists.Remove(playlist);
            await _context.SaveChangesAsync();
        }

        public async Task<PlayList> getById(int id)
        {
            var playlist = await _context.Playlists
                .Include(p => p.Songs)
                .FirstOrDefaultAsync(x => x.Id == id);
            return playlist;
        }
    }
}
