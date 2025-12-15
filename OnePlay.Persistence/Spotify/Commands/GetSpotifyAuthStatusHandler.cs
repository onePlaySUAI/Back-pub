using MediatR;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Application.Spotify.DTOs;
using OnePlay.Domain.Models.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Spotify.Commands
{
    public record GetSpotifyAuthStatusCommand(string sessionId, string userId) : IRequest<SpotifyAuthStatusDto>
    {
    }
    public class GetSpotifyAuthStatusHandler : IRequestHandler<GetSpotifyAuthStatusCommand, SpotifyAuthStatusDto>
    {
        private readonly ISpotifyService _spotifyService;
        public GetSpotifyAuthStatusHandler(ISpotifyService spotifyService)
        {
            _spotifyService = spotifyService;
        }

        public Task<SpotifyAuthStatusDto> Handle(GetSpotifyAuthStatusCommand request, CancellationToken cancellationToken)
        {
            if (!_spotifyService.TryGetUserIdBySessionId(request.sessionId, out var sessionUserId) || sessionUserId != request.userId)
            {
                return Task.FromResult(new SpotifyAuthStatusDto() { status = "unknown" });
            }
            if (_spotifyService.TryGetAuthResult(request.sessionId, out var success))
            {
                return Task.FromResult(new SpotifyAuthStatusDto()
                {
                    status = success ? "success" : "error"
                });
            }

            return Task.FromResult(new SpotifyAuthStatusDto() { status = "pending" });
        }
    }
}
