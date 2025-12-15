using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnePlay.Domain.Models;
using OnePlay.Domain.Models.Auth;

namespace OnePlay.Domain.Stores
{
    public interface IUserRepository
    {
        public Task<User> Create(User user);
        public Task UpdateName(int id, string name);
        public Task UpdatePassword(int id, string hashPassword);
        public Task Delete(int id);
        public Task<User> getById(int id);
        public Task<User> getByName(string name);
        public Task<User> getByPublicId(Guid guid);
        public Task SetRefreshTokenbyId(int id, string token);
        public Task<User> getByRefreshToken(string token);
        public Task UpdateSpotifyTokens(string publicId, string accessToken, string refreshToken, DateTime dateTime);
        public Task<SpotifyTokenResponse> getSpotifyTokensByPublicId(Guid Publicid);
    }
}
