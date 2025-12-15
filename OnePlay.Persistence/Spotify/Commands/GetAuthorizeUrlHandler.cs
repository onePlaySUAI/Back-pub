using MediatR;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Application.Playlist.Commands;
using OnePlay.Application.Playlist.DTOs;
using OnePlay.Application.Spotify.DTOs;
using OnePlay.Application.YoutubeDL.DTOs;
using OnePlay.Domain.Models.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Spotify.Commands
{
    public record GetAuthorizeUrlCommand(string url, string userId) : IRequest<SpotifyAuthDto>
    {
    }

    public class GetAuthorizeUrlHandler : IRequestHandler<GetAuthorizeUrlCommand, SpotifyAuthDto>
    {
        private readonly ISpotifyService _spotifyService;

        public GetAuthorizeUrlHandler(ISpotifyService spotifyService)
        {
            _spotifyService = spotifyService;
        }
        public Task<SpotifyAuthDto> Handle(GetAuthorizeUrlCommand request, CancellationToken cancellationToken)
        {
            var sessionId = _spotifyService.SetSessionId(request.userId);
            var scopes = "user-read-private user-read-email playlist-read-private playlist-read-collaborative";
            var authorizeUrl = $"https://accounts.spotify.com/authorize?" +
                $"client_id={_spotifyService.GetClientId()}&" +
                $"response_type=code&" +
                $"redirect_uri={Uri.EscapeDataString(_spotifyService.GetRedirectUri())}&" +
                $"state={sessionId}&" +
                $"scope={Uri.EscapeDataString(scopes)}&" +
                $"show_dialog=true";
            _spotifyService.SetUriResult(sessionId, request.url);
            return Task.FromResult(new SpotifyAuthDto
            {
                url = authorizeUrl,
                sessionId = sessionId
            });
        }
    }
}