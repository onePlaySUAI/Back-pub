using MediatR;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Application.Playlist.DTOs;
using OnePlay.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.YoutubeDL.Comands
{
    public record GetYouTubeAlbumCommand(string query) : IRequest<PlayListWithFullSongsDto>
    {
    }

    public class GetYouTubeAlbumHandler : IRequestHandler<GetYouTubeAlbumCommand, PlayListWithFullSongsDto>
    {
        private readonly IYouTubeService _youTubeService;
        public GetYouTubeAlbumHandler(IYouTubeService youTubeService)
        {
            _youTubeService = youTubeService;
        }

        public async Task<PlayListWithFullSongsDto> Handle(GetYouTubeAlbumCommand request, CancellationToken cancellationToken)
        {
            return new PlayListWithFullSongsDto( await _youTubeService.GetPlayListWithYouTubeTracks(request.query));
        }
    }
}
