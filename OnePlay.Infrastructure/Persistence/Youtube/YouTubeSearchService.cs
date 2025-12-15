using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Apis.Services;
using Google.Apis.YouTube.v3;
using Microsoft.Extensions.Options;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Domain.Models.YouTube;
using OnePlay.Infrastructure.Option;

namespace OnePlay.Infrastructure.Persistence.Youtube
{
    public class YouTubeSearchService
    {
        private readonly YouTubeService _youTubeService;

        public YouTubeSearchService(IOptions<YouTubeDIOptions> options)
        {
            var settings = options?.Value ?? throw new ArgumentNullException(nameof(options));

            if (string.IsNullOrWhiteSpace(settings.ApiKey))
                throw new ArgumentException("ApiKey must be configured", nameof(settings.ApiKey));

            if (string.IsNullOrWhiteSpace(settings.ApplicationName))
                throw new ArgumentException("ApplicationName must be configured", nameof(settings.ApplicationName));

            _youTubeService = new YouTubeService(new BaseClientService.Initializer
            {
                ApiKey = settings.ApiKey,
                ApplicationName = settings.ApplicationName
            });

        }

        public async Task<List<YouTubeVideo>> SearchVideosAsync(string query, int maxResults = 5)
        {
            var searchRequest = _youTubeService.Search.List("snippet");
            searchRequest.Q = query;
            searchRequest.Type = "video";
            searchRequest.MaxResults = maxResults;

            var searchResponse = await searchRequest.ExecuteAsync();
            var results = searchResponse.Items;
                if(!query.Contains("live", StringComparison.OrdinalIgnoreCase))
                results = results
                .Where(item => !item.Snippet.Title.Contains("live", StringComparison.OrdinalIgnoreCase))
                .ToList();

            var videos = new List<YouTubeVideo>();
            foreach (var item in results)
            {
                videos.Add(new YouTubeVideo
                {
                    VideoId = item.Id.VideoId,
                    Title = item.Snippet.Title
                });
            }

            return videos;
        }

        public async Task<YouTubeVideo> SearchVideoById(string id)
        {
            var videoRequest = _youTubeService.Videos.List("snippet");
            videoRequest.Id = id;

            var videoResponse = await videoRequest.ExecuteAsync();

            var video = videoResponse.Items.FirstOrDefault();
            if (video == null)
                return null;

            return new YouTubeVideo
            {
                VideoId = video.Id,
                Title = video.Snippet.Title
            };
        }

    }
}
