using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Domain.Models;
using OnePlay.Domain.Models.Auth;
using OnePlay.Domain.Stores;
using OnePlay.Infrastructure.Option;
using OnePlay.Infrastructure.Persistence.Services;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace OnePlay.Infrastructure.Persistence.Spotify
{
    public class SpotifyService : IDisposable, ISpotifyService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<SpotifyService>? _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        // Добавляем информацию о времени создания для автоочистки
        private static readonly ConcurrentDictionary<string, SessionData> _authSessions = new();
        private static readonly ConcurrentDictionary<string, bool> _authResults = new();
        private static readonly ConcurrentDictionary<string, string> _uriResults = new();
        
        private readonly UriService _uriService;
        private readonly CancellationTokenSource _cleanupCts = new();
        private readonly Timer _cleanupTimer;
        
        private const int MaxSessionsCount = 10000; // Защита от переполнения
        private const int SessionExpirationMinutes = 15; // Автоочистка старых сессий

        private readonly string clientId;
        private readonly string clientSecret;
        private readonly string redirectUri;

        private class SessionData
        {
            public string UserId { get; set; } = string.Empty;
            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        }

        public SpotifyService(IServiceScopeFactory scopeFactory, UriService uriService, ILogger<SpotifyService> logger, IHttpClientFactory httpClientFactory, IOptions<SpotifyOptions> options)
        {
            _scopeFactory = scopeFactory;
            _uriService = uriService;
            _logger = logger;
            _httpClientFactory = httpClientFactory;

            var settings = options?.Value ?? throw new ArgumentNullException(nameof(options));

            if (string.IsNullOrWhiteSpace(settings.ClientId))
                throw new ArgumentException("ClientId must be configured", nameof(settings.ClientId));

            if (string.IsNullOrWhiteSpace(settings.ClientSecret))
                throw new ArgumentException("ClientSecret must be configured", nameof(settings.ClientSecret));

            if (string.IsNullOrWhiteSpace(settings.RedirectUri))
                throw new ArgumentException("RedirectUri must be configured", nameof(settings.RedirectUri));

            clientId = settings.ClientId;
            clientSecret = settings.ClientSecret;
            redirectUri = settings.RedirectUri;

            // Периодическая очистка устаревших сессий каждые 5 минут
            _cleanupTimer = new Timer(CleanupExpiredSessions, null, TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5));
        }

        private void CleanupExpiredSessions(object? state)
        {
            try
            {
                var expiredTime = DateTime.UtcNow.AddMinutes(-SessionExpirationMinutes);
                var expiredSessions = _authSessions
                    .Where(kvp => kvp.Value.CreatedAt < expiredTime)
                    .Select(kvp => kvp.Key)
                    .ToList();

                foreach (var sessionId in expiredSessions)
                {
                    _authSessions.TryRemove(sessionId, out _);
                    _authResults.TryRemove(sessionId, out _);
                    _uriResults.TryRemove(sessionId, out _);
                }

                if (expiredSessions.Count > 0)
                {
                    _logger?.LogInformation("Cleaned up {Count} expired sessions", expiredSessions.Count);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error during cleanup of expired sessions");
            }
        }

        public async Task RefreshTokenInternal(string userId, string clientId, string clientSecret)
        {
            if (!Guid.TryParse(userId, out var publicId))
                throw new ArgumentException("Invalid user ID format");
    
            using var scope = _scopeFactory.CreateScope();
            var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();

            var tokenResponse = await userRepository.getSpotifyTokensByPublicId(publicId);

            if (tokenResponse == null)
                throw new Exception("User not found");

            if (string.IsNullOrEmpty(tokenResponse.Refresh_token))
                throw new Exception("Refresh token not found. Please re-authorize with Spotify.");

            var client = _httpClientFactory.CreateClient();
            var parameters = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", "refresh_token"),
                new KeyValuePair<string, string>("refresh_token", tokenResponse.Refresh_token),
                new KeyValuePair<string, string>("client_id", clientId),
                new KeyValuePair<string, string>("client_secret", clientSecret)
            });

            var response = await client.PostAsync("https://accounts.spotify.com/api/token", parameters);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Failed to refresh token: {content}");

            var newTokenResponse = JsonSerializer.Deserialize<SpotifyTokenResponse>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (newTokenResponse == null || string.IsNullOrEmpty(newTokenResponse.Access_token))
                throw new Exception("Invalid token response from Spotify");

            // Если Spotify не вернул новый refresh token, используем старый
            var newRefreshToken = string.IsNullOrEmpty(newTokenResponse.Refresh_token)
                ? tokenResponse.Refresh_token
                : newTokenResponse.Refresh_token;

            // Используем userId (строку), так как метод UpdateSpotifyTokens принимает string publicId
            await userRepository.UpdateSpotifyTokens(
                userId,
                newTokenResponse.Access_token,
                newRefreshToken,
                DateTime.UtcNow.AddSeconds(newTokenResponse.Expires_in));
        }

        public void CleanupSessionDelayed(string sessionId, int delaySeconds = 60)
        {
            // Используем CancellationToken для возможности отмены при shutdown
            _ = Task.Run(async () =>
            {
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(delaySeconds), _cleanupCts.Token);
                    
                    _authSessions.TryRemove(sessionId, out _);
                    _authResults.TryRemove(sessionId, out _);
                    _uriResults.TryRemove(sessionId, out _);
                    
                    _logger?.LogDebug("Cleaned up session {SessionId}", sessionId);
                }
                catch (OperationCanceledException)
                {
                    // Приложение завершается - это нормально
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Error during delayed cleanup for session {SessionId}", sessionId);
                }
            }, _cleanupCts.Token);
        }

        public bool TryGetUserIdBySessionId(string sessionId, out string userId)
        {
            if (_authSessions.TryGetValue(sessionId ?? string.Empty, out var sessionData))
            {
                userId = sessionData.UserId;
                return true;
            }
            userId = string.Empty;
            return false;
        }

        public bool TryGetCustomRedirectUri(string sessionId, out string uri)
        {
            return _uriResults.TryGetValue(sessionId ?? string.Empty, out uri);
        }

        public bool TryGetAuthResult(string sessionId, out bool result)
        {
            return _authResults.TryGetValue(sessionId ?? string.Empty, out result);
        }

        public void SetAuthResult(string sessionId, bool result)
        {
            _authResults[sessionId] = result;
        }

        public void SetUriResult(string sessionId, string uri)
        {
            _uriResults[sessionId] = uri;
        }

        public string SetSessionId(string userId)
        {
            // Защита от переполнения памяти
            if (_authSessions.Count >= MaxSessionsCount)
            {
                _logger?.LogWarning("Session limit reached ({Limit}), forcing cleanup", MaxSessionsCount);
                CleanupExpiredSessions(null);
                
                // Если всё ещё переполнен - удаляем самые старые
                if (_authSessions.Count >= MaxSessionsCount)
                {
                    var oldestSessions = _authSessions
                        .OrderBy(kvp => kvp.Value.CreatedAt)
                        .Take(100)
                        .Select(kvp => kvp.Key)
                        .ToList();
                    
                    foreach (var oldSession in oldestSessions)
                    {
                        _authSessions.TryRemove(oldSession, out _);
                        _authResults.TryRemove(oldSession, out _);
                        _uriResults.TryRemove(oldSession, out _);
                    }
                }
            }

            var sessionId = Guid.NewGuid().ToString();
            _authSessions[sessionId] = new SessionData { UserId = userId };
            return sessionId;
        }

        public string GetCompletionHtml(string status, string message, string? redirectUri = null)
        {
            // Если URI не передан, используем дефолтный deep link
            var finalRedirectUri = string.IsNullOrWhiteSpace(redirectUri)
                ? "exp://192.168.0.106%3A8081/--/(screens)/awaitSpotifyResponse\r\n"
                : _uriService.TryDecodeUri(redirectUri);

            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1'>
    <title>OnePlay - Spotify Authorization</title>
    <style>
        body {{
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Oxygen, Ubuntu, sans-serif;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
            margin: 0;
            background: linear-gradient(135deg, #1DB954 0%, #191414 100%);
        }}
        .container {{
            text-align: center;
            background: white;
            padding: 40px;
            border-radius: 12px;
            box-shadow: 0 4px 20px rgba(0,0,0,0.3);
        }}
        .icon {{
            font-size: 64px;
            margin-bottom: 20px;
        }}
        h1 {{
            color: #333;
            margin: 0 0 10px 0;
        }}
        p {{
            color: #666;
            margin: 0;
        }}
        .success {{ color: #1DB954; }}
        .error {{ color: #E74C3C; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='icon {(status == "success" ? "success" : "error")}'>
            {(status == "success" ? "✓" : "✗")}
        </div>
        <h1 class='{(status == "success" ? "success" : "error")}'>
            {(status == "success" ? "Success!" : "Error")}
        </h1>
        <p>{message}</p>
        <p style='margin-top: 20px; font-size: 14px; color: #999;'>
            Redirecting to app...
        </p>
    </div>
    <script>
        // Попытка отправить сигнал в мобильное приложение через deep link
        try {{
            window.location.href = '{finalRedirectUri}';
        }} catch(e) {{
            console.error('Redirect failed:', e);
        }}
        
       
    </script>
</body>
</html>";
        }

        public string GetClientId() => clientId;
        public string GetClientSecret() => clientSecret;
        public string GetRedirectUri() => redirectUri;

        public void Dispose()
        {
            _cleanupCts.Cancel();
            _cleanupTimer?.Dispose();
            _cleanupCts.Dispose();
        }
    }
}
