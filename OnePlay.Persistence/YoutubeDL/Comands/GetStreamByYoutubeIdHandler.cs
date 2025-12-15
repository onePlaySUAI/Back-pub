using MediatR;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Application.YoutubeDL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.YoutubeDL.Comands
{
    public record GetStreamByYoutubeIdCommand(string youtubeId, bool isSafary) : IRequest<YoutubeSongDto>
    {
    }

    public class GetStreamByYoutubeIdHandler : IRequestHandler<GetStreamByYoutubeIdCommand, YoutubeSongDto>
    {
        private readonly IYouTubeService _youTubeService;
        public GetStreamByYoutubeIdHandler(IYouTubeService youTubeService)
        {
            _youTubeService = youTubeService;
        }

        public async Task<YoutubeSongDto> Handle(GetStreamByYoutubeIdCommand request, CancellationToken cancellationToken)
        {
            return await _youTubeService.GetYoutubeSongByYouTubeId(request.youtubeId, request.isSafary);
        }
    }
}
