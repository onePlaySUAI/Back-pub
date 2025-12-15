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
    public interface ISongRepository
    {
        public Task<YoutubeSong> Create(YoutubeSong song);
        public Task Delete(string YouTubeId);
        public Task<YoutubeSong> getByYouTubeId(string YouTubeId);
        public Task<YoutubeSong> getByArtistNameAndName(string artistName, string name);
    }
}
