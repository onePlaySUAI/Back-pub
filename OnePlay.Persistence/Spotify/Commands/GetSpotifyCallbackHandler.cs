using MediatR;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Application.Spotify.DTOs;
using OnePlay.Domain.Models;
using OnePlay.Domain.Stores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OnePlay.Application.Spotify.Commands
{
    public record GetSpotifyCallbackCommand(string code, string state,string error) : IRequest<string>
    {
    }
    public class GetSpotifyCallbackHandler : IRequestHandler<GetSpotifyCallbackCommand, string>
    {
        public readonly ISpotifyService _spotifyService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IUserRepository _userRepository;
        public GetSpotifyCallbackHandler(ISpotifyService spotifyService, IHttpClientFactory httpClientFactory, IUserRepository userRepository)
        {
            _httpClientFactory = httpClientFactory;
            _spotifyService = spotifyService;
            _userRepository = userRepository;
        }
        public async Task<string> Handle(GetSpotifyCallbackCommand request, CancellationToken cancellationToken)
        {
          
            _spotifyService.TryGetCustomRedirectUri(request.state, out var customRedirectUri);

            if (!string.IsNullOrEmpty(request.error))
            {
                if (!string.IsNullOrEmpty(request.state))
                {
                    _spotifyService.SetAuthResult(request.state, false);

                    _spotifyService.CleanupSessionDelayed(request.state);
                }
                return _spotifyService.GetCompletionHtml("error", $"Authorization failed: {request.error}", customRedirectUri);
            }

            if (string.IsNullOrEmpty(request.code) || string.IsNullOrEmpty(request. state))
            {
                throw new Exception("Invalid callback parameters");
            }

            if (!_spotifyService.TryGetUserIdBySessionId(request.state, out var userId))
            {
                throw new Exception("Invalid or expired session");
            }

            try
            {
                var client = _httpClientFactory.CreateClient();

                var credentials = Convert.ToBase64String(
                    System.Text.Encoding.UTF8.GetBytes($"{_spotifyService.GetClientId()}:{_spotifyService.GetClientSecret()}"));
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);

                var parameters = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("grant_type", "authorization_code"),
                    new KeyValuePair<string, string>("code", request.code),
                    new KeyValuePair<string, string>("redirect_uri", _spotifyService.GetRedirectUri())
                });

                var response = await client.PostAsync("https://accounts.spotify.com/api/token", parameters);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _spotifyService.SetAuthResult(request.state, false);
                    _spotifyService.CleanupSessionDelayed(request.state);
                    return _spotifyService.GetCompletionHtml("error", $"Token exchange failed: {content}", customRedirectUri);
                }

                var tokenResponse = JsonSerializer.Deserialize<SpotifyTokenResponse>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.Access_token))
                {
                    _spotifyService.SetAuthResult(request.state, false);
                    _spotifyService.CleanupSessionDelayed(request.state);
                    return _spotifyService.GetCompletionHtml("error", "Invalid token response", customRedirectUri);
                }
                await _userRepository.UpdateSpotifyTokens(
                    userId,
                    tokenResponse.Access_token,
                    tokenResponse.Refresh_token,
                    DateTime.UtcNow.AddSeconds(tokenResponse.Expires_in));

                _spotifyService.SetAuthResult(request.state, true);

                _spotifyService.CleanupSessionDelayed(request.state);

                return _spotifyService.GetCompletionHtml("success", "Authorization successful! Redirecting...", customRedirectUri);
            }
            catch (Exception ex)
            {
                _spotifyService.SetAuthResult(request.state, false);
                _spotifyService.CleanupSessionDelayed(request.state);
                return _spotifyService.GetCompletionHtml("error", ex.Message, customRedirectUri);
            }
        }
    }
}
