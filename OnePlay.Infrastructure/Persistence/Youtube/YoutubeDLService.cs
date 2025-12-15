using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Domain.Models.YouTube;
using OnePlay.Infrastructure.Option;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using YoutubeDLSharp;

namespace OnePlay.Infrastructure.Persistence.Youtube
{
    public class YoutubeDLService
    {
        private readonly YoutubeDL _ytdl;
        private static readonly HashSet<string> AllowedAudioCodecs = new(StringComparer.OrdinalIgnoreCase)
        {
            "aac", "mp4a", // AAC
            "aiff", // AIFF
            "wav", "wave", "pcm", // WAVE
            "mp3", "mpeg", // MPEG-3
            "m4a" // MPEG-4 audio
        };

        public YoutubeDLService(IOptions<YouTubeDIOptions> options)
        {
            _ytdl = new YoutubeDL();
                if (OperatingSystem.IsWindows())
                {
                    var ffmpegPath = options?.Value?.FFmPegPath
                     ?? throw new ArgumentException("FFmPegPath must be configured", nameof(options));
                    _ytdl.YoutubeDLPath = options.Value.YoutubeDLPath;
                    _ytdl.FFmpegPath = ffmpegPath;
                }
                else if (OperatingSystem.IsLinux())
                {
                var ffmpegPath = options?.Value?.FFmPegPathLinux
                     ?? throw new ArgumentException("FFmPegPath must be configured", nameof(options));
                    _ytdl.YoutubeDLPath = options.Value.YoutubeDLPathLinux;
                    _ytdl.FFmpegPath = ffmpegPath;
                }
                else
                {
                    throw new PlatformNotSupportedException("Only Windows and Linux are supported");
                }
        }

        private bool IsAllowedAudioFormat(string audioCodec)
        {
            if (string.IsNullOrEmpty(audioCodec))
                return false;

            return AllowedAudioCodecs.Any(codec => audioCodec.Contains(codec, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<string> GetStreamUrl(string url, bool useSafariHeaders = false)
        {
            if (!YoutubeLinkHelper.IsValidYouTubeUrl(url))
                throw new Exception("Incorrect url " + url);

            var res = await _ytdl.RunVideoDataFetch(url);

            if (!res.Success || res.Data == null)
                throw new Exception("Can't fetch stream info for " + url);

            // 1. Чистый аудио поток с разрешенными форматами
            var bestAudio = res.Data.Formats
                .Where(f => f.AudioBitrate > 0 && 
                           string.IsNullOrEmpty(f.VideoCodec) && 
                           IsAllowedAudioFormat(f.AudioCodec))
                .OrderByDescending(f => f.AudioCodec?.ToLower().Contains("mp3") == true ? 1 : 0)
                .ThenByDescending(f => f.AudioBitrate)
                .FirstOrDefault();

            if (bestAudio != null)
                return ApplySafariHeadersIfNeeded(bestAudio.Url, useSafariHeaders);

            // 2. Если нет — берём muxed с разрешенными форматами
            var muxed = res.Data.Formats
                .Where(f => f.AudioBitrate > 0 && 
                           !string.IsNullOrEmpty(f.VideoCodec) && 
                           IsAllowedAudioFormat(f.AudioCodec))
                .OrderByDescending(f => f.VideoCodec?.ToLower().Contains("mp4") == true || 
                                        f.VideoCodec?.ToLower().Contains("avc") == true ? 1 : 0)
                .ThenByDescending(f => f.AudioBitrate)
                .FirstOrDefault();

            if (muxed != null)
                return ApplySafariHeadersIfNeeded(muxed.Url, useSafariHeaders);

            throw new Exception("No playable stream found for " + url);
        }

        private string ApplySafariHeadersIfNeeded(string streamUrl, bool useSafariHeaders)
        {
            if (!useSafariHeaders)
                return streamUrl;

            // Добавляем параметры с заголовками Safari iPhone к URL
            var separator = streamUrl.Contains('?') ? "&" : "?";
            var headers = Uri.EscapeDataString(
                "User-Agent: Mozilla/5.0 (iPhone; CPU iPhone OS 17_0 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.0 Mobile/15E148 Safari/604.1|" +
                "Accept: */*|" +
                "Accept-Language: ru-RU,ru;q=0.9,en-US;q=0.8,en;q=0.7|" +
                "Accept-Encoding: identity|" +
                "Referer: https://www.youtube.com/|" +
                "Origin: https://www.youtube.com"
            );
            
            return $"{streamUrl}{separator}headers={headers}";
        }

        public async Task<List<YouTubeVideo>> SearchVideosAsync(string query, int maxResults = 5)
        {
            var res = await _ytdl.RunVideoDataFetch($"ytsearch{maxResults}:{query}");

            if (!res.Success || res.Data == null)
                return new List<YouTubeVideo>();

            var items = res.Data.Entries ?? new[] { res.Data };

            var videos = items
                .Where(v => v != null)
                .Select(v => new YouTubeVideo
                {
                    VideoId = v.ID,
                    Title = v.Title
                })
                .ToList();

            // Фильтр live
            if (!query.Contains("live", StringComparison.OrdinalIgnoreCase))
                videos = videos
                    .Where(v => !v.Title.Contains("live", StringComparison.OrdinalIgnoreCase))
                    .ToList();

            return videos;
        }

        public async Task<YouTubeVideo?> SearchVideoById(string id)
        {
            var res = await _ytdl.RunVideoDataFetch($"https://www.youtube.com/watch?v={id}");

            if (!res.Success || res.Data == null)
                return null;

            return new YouTubeVideo
            {
                VideoId = id,
                Title = res.Data.Title
            };
        }
    }
}
