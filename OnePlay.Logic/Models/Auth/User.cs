using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Domain.Models.Auth
{
    public enum Role
    {
        SpotifyAcc = 1
    }
    public class User
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string HashPassword { get; set; }
        public Guid PublicId { get; set; }
        public List<Role> Roles { get; set; }
        public string? RefreshToken { get; set; }
        public string? SpotifyAccessToken { get; set; }
        public string? SpotifyRefreshToken { get; set; }
        public DateTime? SpotifyTokenExpireTime { get; set; }
    }
}
