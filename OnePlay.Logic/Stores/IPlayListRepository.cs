using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnePlay.Domain.Interfaces;
using OnePlay.Domain.Models;
using OnePlay.Domain.Models.Auth;

namespace OnePlay.Domain.Stores
{
    public interface IPlayListRepository
    {
        public Task<PlayList> Create(PlayList playList);
        public Task<PlayList> UpdateName(int id, string name);
        public Task<PlayList> AddSongsIntoPlayListById(int id, List<PlaylistSong> songs);
        public Task<PlayList> RemoveSongsIntoPlayListById(int id, List<Guid> songs);
        public Task Delete(int id);
        public Task<PlayList> getById(int id);
    }
}
