using MediatR;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Application.Spotify.DTOs;
using OnePlay.Domain.Models.Auth;
using OnePlay.Domain.Stores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Spotify.Commands
{
    public record GetSpotifyTokenCommand(string userId, Guid publicId) : IRequest<string>
    {
    }
    public class GetSpotifyTokenHandler: IRequestHandler<GetSpotifyTokenCommand, string>
    {
        private readonly ISpotifyService _spotifyService;
        private readonly IUserRepository _userRepository;
        public GetSpotifyTokenHandler(ISpotifyService spotifyService, IUserRepository userRepository)
        {
            _spotifyService = spotifyService;
            _userRepository = userRepository;
        }

        public async Task<string> Handle(GetSpotifyTokenCommand request, CancellationToken cancellationToken)
        {
            var tokenResponse = await _userRepository.getSpotifyTokensByPublicId(request.publicId);

            if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.Access_token))
                throw new Exception ("Spotify account not connected");

            if (tokenResponse.Expires_in <= 0)
            {
                    await _spotifyService.RefreshTokenInternal(request.userId, _spotifyService.GetClientId(), _spotifyService.GetClientSecret());
                    tokenResponse = await _userRepository.getSpotifyTokensByPublicId(request.publicId);
            }

            return tokenResponse.Access_token;
        }
    }
}
