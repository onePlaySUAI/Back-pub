using MediatR;
using OnePlay.Application.Playlist.DTOs;
using OnePlay.Domain.Models;
using OnePlay.Domain.Stores;

namespace OnePlay.Application.Playlist.Commands
{
    // GET BY ID (Query, не Command)
    public record GetPlaylistByIdQuery(int PlaylistId) : IRequest<PlayListWithFullSongsDto>;
    
    public class GetPlaylistByIdHandler : IRequestHandler<GetPlaylistByIdQuery, PlayListWithFullSongsDto>
    {
        private readonly IPlayListRepository _playListRepository;
        
        public GetPlaylistByIdHandler(IPlayListRepository playListRepository)
        {
            _playListRepository = playListRepository;
        }
        
        public async Task<PlayListWithFullSongsDto> Handle(GetPlaylistByIdQuery request, CancellationToken cancellationToken)
        {
            var playlist = await _playListRepository.getById(request.PlaylistId);
            return new PlayListWithFullSongsDto(playlist);
        }
    }
}