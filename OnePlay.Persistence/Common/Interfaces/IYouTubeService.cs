using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnePlay.Application.YoutubeDL.DTOs;
using OnePlay.Domain.Models;

namespace OnePlay.Application.Common.Interfaces
{
    public interface IYouTubeService
    {
        public Task<YoutubeSongDto> GetYouTubeSongByQuery(string query, bool needToLoadStream = false, bool isSafary = false);
        public Task<PlayList> GetPlayListWithYouTubeTracks(string query);
        public Task<List<LastTrackDto>> GetListOfLastFfTracks(string query);
        public Task<List<YoutubeSongDto>> GetYouTubeListOfSongsByQuery(string query, int size);
        public Task<YoutubeSongDto> GetYoutubeSongByYouTubeId(string youtubeId, bool IsSafary = false, bool needStream = true);
    }
}
