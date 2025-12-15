using MediatR;
using OnePlay.Domain.Stores;

namespace OnePlay.Application.Playlist.Commands
{
    // DELETE
    public record DeletePlaylistCommand(int PlaylistId) : IRequest<Unit>;
    
    public class DeletePlaylistHandler : IRequestHandler<DeletePlaylistCommand, Unit>
    {
        private readonly IPlayListRepository _playListRepository;
        
        public DeletePlaylistHandler(IPlayListRepository playListRepository)
        {
            _playListRepository = playListRepository;
        }
        
        public async Task<Unit> Handle(DeletePlaylistCommand request, CancellationToken cancellationToken)
        {
            await _playListRepository.Delete(request.PlaylistId);
            return Unit.Value;
        }
    }
}