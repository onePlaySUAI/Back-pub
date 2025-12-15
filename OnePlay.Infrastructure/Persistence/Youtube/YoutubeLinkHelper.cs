using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace OnePlay.Infrastructure.Persistence.Youtube
{
    public class YoutubeLinkHelper
    {
        private static readonly Regex YouTubeRegex = new Regex(
        @"^(https?:\/\/)?(www\.)?(youtube\.com\/watch\?v=|youtu\.be\/)[\w-]{11}(&.+)?$",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static bool IsValidYouTubeUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            return YouTubeRegex.IsMatch(url);
        }
    }
}
