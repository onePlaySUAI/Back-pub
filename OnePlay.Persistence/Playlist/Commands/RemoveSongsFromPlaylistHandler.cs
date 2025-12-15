using MediatR;
using OnePlay.Application.Playlist.DTOs;
using OnePlay.Domain.Models;
using OnePlay.Domain.Stores;

namespace OnePlay.Application.Playlist.Commands
{
    // REMOVE SONGS
    public record RemoveSongsFromPlaylistCommand(int PlaylistId, List<Guid> SongLocalIds) : IRequest<PlayListWithFullSongsDto>;
    
    public class RemoveSongsFromPlaylistHandler : IRequestHandler<RemoveSongsFromPlaylistCommand, PlayListWithFullSongsDto>
    {
        private readonly IPlayListRepository _playListRepository;
        
        public RemoveSongsFromPlaylistHandler(IPlayListRepository playListRepository)
        {
            _playListRepository = playListRepository;
        }
        
        public async Task<PlayListWithFullSongsDto> Handle(RemoveSongsFromPlaylistCommand request, CancellationToken cancellationToken)
        {
            var updatedPlaylist = await _playListRepository.RemoveSongsIntoPlayListById(request.PlaylistId, request.SongLocalIds);
            return new PlayListWithFullSongsDto(updatedPlaylist);
        }
    }
}