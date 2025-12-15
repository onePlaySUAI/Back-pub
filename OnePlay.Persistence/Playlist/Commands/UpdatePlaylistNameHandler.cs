using MediatR;
using OnePlay.Application.Playlist.DTOs;
using OnePlay.Domain.Models;
using OnePlay.Domain.Stores;

namespace OnePlay.Application.Playlist.Commands
{
    // UPDATE NAME
    public record UpdatePlaylistNameCommand(int Id, string Name) : IRequest<PlayListWithFullSongsDto>;
    
    public class UpdatePlaylistNameHandler : IRequestHandler<UpdatePlaylistNameCommand, PlayListWithFullSongsDto>
    {
        private readonly IPlayListRepository _playListRepository;
        
        public UpdatePlaylistNameHandler(IPlayListRepository playListRepository)
        {
            _playListRepository = playListRepository;
        }
        
        public async Task<PlayListWithFullSongsDto> Handle(UpdatePlaylistNameCommand request, CancellationToken cancellationToken)
        {
            var updatedPlaylist = await _playListRepository.UpdateName(request.Id, request.Name);
            return new PlayListWithFullSongsDto(updatedPlaylist);
        }
    }
}