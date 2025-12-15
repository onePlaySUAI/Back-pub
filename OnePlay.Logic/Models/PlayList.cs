using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnePlay.Domain.Interfaces;
using OnePlay.Domain.Models.Auth;

namespace OnePlay.Domain.Models
{
    public class PlayList
    {
        public List<PlaylistSong> Songs { get; set; } = new();
        public int Id { get; set; }
        public int Count { get; set; }
        public Guid PublicId { get; set; }
        public User? User { get; private set; }
        public int? UserId { get;  set; }
        public string? Name { get; private set; }
        public string? AuthorName { get; private set; }

        private PlayList() { } // для EF Core

        public PlayList(string name, string authorName)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            AuthorName = authorName ?? throw new ArgumentNullException(nameof(authorName));
        }

        public PlayList(User user)
        {
            User = user ?? throw new ArgumentNullException(nameof(user));
            UserId = user.Id;
        }
    }

}
