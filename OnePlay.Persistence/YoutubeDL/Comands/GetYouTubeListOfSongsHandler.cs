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
    public record GetYouTubeListOfSongsCommand(string query, int size) : IRequest<List<YoutubeSongDto>>
    {
    }

    public class GetYouTubeListOfSongsHandler : IRequestHandler<GetYouTubeListOfSongsCommand, List<YoutubeSongDto>>
    {
        private readonly IYouTubeService _youTubeService;
        public GetYouTubeListOfSongsHandler(IYouTubeService youTubeService)
        {
            _youTubeService = youTubeService;
        }

        public async Task<List<YoutubeSongDto>> Handle(GetYouTubeListOfSongsCommand request, CancellationToken cancellationToken)
        {
            return await _youTubeService.GetYouTubeListOfSongsByQuery(request.query, request.size);
        }
    }
}
