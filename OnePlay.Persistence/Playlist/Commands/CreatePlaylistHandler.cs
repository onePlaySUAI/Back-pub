using MediatR;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Application.Playlist;
using OnePlay.Application.Playlist.DTOs;
using OnePlay.Domain.Models;
using OnePlay.Domain.Stores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Playlist.Commands
{
    public record CreatePlaylistCommand(PlayListDto playList) : IRequest<PlayListWithFullSongsDto>
    {
    }
    public class CreatePlaylistHandler : IRequestHandler<CreatePlaylistCommand, PlayListWithFullSongsDto>
    {
        private readonly IPlayListRepository _playListRepository;
        private readonly IYouTubeService _youTubeService;
        public CreatePlaylistHandler(IPlayListRepository playListRepository, IYouTubeService youTubeService)
        {
            _playListRepository = playListRepository;
            _youTubeService = youTubeService;
        }
        public async Task<PlayListWithFullSongsDto> Handle(CreatePlaylistCommand request, CancellationToken cancellationToken)
        {
            // Создаем задачи для получения информации о песнях
            var songTasks = request.playList.Songs.Select(async s =>
            {
                var song = await _youTubeService.GetYoutubeSongByYouTubeId(s.YouTubeId);
                return new PlaylistSong()
                {
                    Type = s.Type,
                    LastFMMbId = s.LastFMMbId,
                    YouTubeId = s.YouTubeId,
                    SpotifyId = s.SpotifyId,
                    localId = Guid.NewGuid(),
                    AlbumName = song.AlbumName,
                    AuthorName = song.AuthorName,
                    Name = song.Name
                };
            });
            
            // Ожидаем выполнения всех задач и конвертируем в список
            var songs = (await Task.WhenAll(songTasks)).ToList();
            
            var p = new PlayList(request.playList.Name, request.playList.AuthorName)
            {
                Songs = songs,
                Count = songs.Count,
                PublicId = Guid.NewGuid(),
                UserId = request.playList.UserId, 
            };
            
            var createdPlaylist = await _playListRepository.Create(p);
            var answ = new PlayListWithFullSongsDto(createdPlaylist);
            return answ;
        }
    }
 
}
