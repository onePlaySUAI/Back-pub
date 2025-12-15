using MediatR;
using OnePlay.Application.Auth.Comands;
using OnePlay.Application.Auth.Dtos;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Application.YoutubeDL.DTOs;
using OnePlay.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.YoutubeDL.Comands
{
    public record GetYouTubeSongCommand(string query, bool isSafary= false) : IRequest<YoutubeSongDto>
    {
    }

    public class GetYouTubeSongHandler : IRequestHandler<GetYouTubeSongCommand, YoutubeSongDto>
    {
        private readonly IYouTubeService _youTubeService;
        public GetYouTubeSongHandler(IYouTubeService youTubeService)
        {
            _youTubeService = youTubeService;
        }

        public async Task<YoutubeSongDto> Handle(GetYouTubeSongCommand request, CancellationToken cancellationToken)
        {
            return await _youTubeService.GetYouTubeSongByQuery(request.query, true, request.isSafary);
        }
    }
}
