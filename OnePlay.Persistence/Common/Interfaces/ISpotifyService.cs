using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Common.Interfaces
{
    public interface ISpotifyService
    {
        public Task RefreshTokenInternal(string userId, string clientId, string clientSecret);
        public void CleanupSessionDelayed(string sessionId, int delaySeconds = 60);
        public bool TryGetUserIdBySessionId(string sessionId, out string userId);
        public bool TryGetCustomRedirectUri(string sessionId, out string uri);
        public bool TryGetAuthResult(string sessionId, out bool result);
        public void SetAuthResult(string sessionId, bool result);
        public void SetUriResult(string sessionId, string uri);
        public string SetSessionId(string userId);
        public string GetCompletionHtml(string status, string message, string? redirectUri = null);
        public string GetClientId();
        public string GetClientSecret();
        public string GetRedirectUri();
    }
}
