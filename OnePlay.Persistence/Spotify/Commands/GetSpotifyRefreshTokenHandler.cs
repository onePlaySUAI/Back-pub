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
    public record GetSpotifyRefreshTokenCommand(string userId) : IRequest<bool>
    {
    }
    public class GetSpotifyRefreshTokenHandler : IRequestHandler<GetSpotifyRefreshTokenCommand, bool>
    {
        private readonly ISpotifyService _spotifyService;
        public GetSpotifyRefreshTokenHandler(ISpotifyService spotifyService)
        {
            _spotifyService = spotifyService;
        }
        public async Task<bool> Handle(GetSpotifyRefreshTokenCommand request, CancellationToken cancellationToken)
        {
            await _spotifyService.RefreshTokenInternal(request.userId, _spotifyService.GetClientId(), _spotifyService.GetClientSecret());
            return true;
        }
    }
}
