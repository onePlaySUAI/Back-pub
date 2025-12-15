using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Domain.Interfaces
{
    public interface ISong
    {
        public string Name { get; set; }
        public string AuthorName { get; set; }
       public string AlbumName { get; set; }
       public SongType Type { get; set; }
    }

    public enum SongType
    {
        Local = 0,
        Spotify = 1,
        Youtube = 2,
    }
}
