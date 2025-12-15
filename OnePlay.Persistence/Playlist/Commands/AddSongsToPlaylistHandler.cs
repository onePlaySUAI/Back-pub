using MediatR;
using OnePlay.Application.Playlist.DTOs;
using OnePlay.Domain.Models;
using OnePlay.Domain.Stores;

namespace OnePlay.Application.Playlist.Commands
{
    // ADD SONGS
    public record AddSongsToPlaylistCommand(int PlaylistId, List<PlaylistSong> Songs) : IRequest<PlayListDto>;
    
    public class AddSongsToPlaylistHandler : IRequestHandler<AddSongsToPlaylistCommand, PlayListDto>
    {
        private readonly IPlayListRepository _playListRepository;
        
        public AddSongsToPlaylistHandler(IPlayListRepository playListRepository)
        {
            _playListRepository = playListRepository;
        }
        
        public async Task<PlayListDto> Handle(AddSongsToPlaylistCommand request, CancellationToken cancellationToken)
        {
            var updatedPlaylist = await _playListRepository.AddSongsIntoPlayListById(request.PlaylistId, request.Songs);
            return new PlayListDto(updatedPlaylist);
        }
    }
}