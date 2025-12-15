using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using OnePlay.Domain.Models;
using OnePlay.Domain.Models.Auth;
using OnePlay.Domain.Stores;

namespace OnePlay.Infrastructure.Persistence.Stores
{
    public class UserRepository : IUserRepository
    {
        private readonly DataBaseContext _context;
        public UserRepository(DataBaseContext context) {
            _context = context;
        }
        public async Task<User> Create(User user)
        {
          user.PublicId = Guid.NewGuid();

          await _context.Users.AddAsync(user);
          await  _context.SaveChangesAsync();
          return user;
        }

        public async Task Delete(int id)
        {
            var u = await getById(id);
            if (u != null)
            {
                _context.Users.Remove(u);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new Exception("incorrect id");
            }
        }

        public async Task<User> getById(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id).ConfigureAwait(false);
        }

        public async Task<User> getByPublicyId(Guid Publicid)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.PublicId == Publicid).ConfigureAwait(false);
        }

        public async Task<User> getByName(string name)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Name == name).ConfigureAwait(false);
        }

        public async Task<User> getByPublicId(Guid guid)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.PublicId ==guid).ConfigureAwait(false);
        }

        public async Task<User> getByRefreshToken(string token)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.RefreshToken == token).ConfigureAwait(false);
        }

        public async Task SetRefreshTokenbyId(int id, string token)
        {
            var u = await getById(id);
            if (u != null)
            {
                u.RefreshToken = token;
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new Exception("incorrect id");
            }
        }

        public async Task UpdateName(int id, string name)
        {
            var u = await getById(id);
            if (u != null)
            {
                u.Name = name;
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new Exception("incorrect id");
            }
        }

        public  async Task UpdatePassword(int id, string hashPassword)
        {
            var u = await getById(id);
            if (u != null)
            {
                u.HashPassword = hashPassword;
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new Exception("incorrect id");
            }
        }

        public async Task UpdateSpotifyTokens(string publicId, string accessToken, string refreshToken, DateTime dateTime)
        {
            var pId = new Guid(publicId);
            var u = await getByPublicId(pId);
            if (u != null)
            {
                u.SpotifyAccessToken = accessToken;
                u.SpotifyRefreshToken = refreshToken;
                u.SpotifyTokenExpireTime = dateTime;
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new Exception("incorrect id");
            }
        }

        public async Task<SpotifyTokenResponse> getSpotifyTokensByPublicId(Guid Publicid)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => u.PublicId == Publicid)
                .Select(u => new SpotifyTokenResponse
                {
                    Access_token = u.SpotifyAccessToken ?? string.Empty,
                    Refresh_token = u.SpotifyRefreshToken ?? string.Empty,
                    Token_type = "Bearer",
                    Expires_in = u.SpotifyTokenExpireTime.HasValue 
                        ? (int)(u.SpotifyTokenExpireTime.Value - DateTime.UtcNow).TotalSeconds 
                        : 0,
                    Scope = string.Empty
                })
                .FirstOrDefaultAsync()
                .ConfigureAwait(false);
        }
    }
}
