using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Domain.Models.Auth;
using System.IdentityModel.Tokens.Jwt;
using OnePlay.Infrastructure.Option;

namespace OnePlay.Infrastructure.Auth
{
    public class JwtTokenGenerator : IJwtTokenGenerator
    {
        private readonly AuthOptions _jwtOptions;
        public JwtTokenGenerator(IOptions<AuthOptions> jwtopt)
        {
            _jwtOptions = jwtopt.Value;
        }
        public string GenerateJwtToken(User user)
        {
            List<Claim> claims = new List<Claim>{
                new("userId", user.PublicId.ToString()),
                new Claim(ClaimTypes.Name, user.Name)
            };
            claims.AddRange(user.Roles.Select(role => new Claim(ClaimTypes.Role, role.ToString())));
            var signingCredentital = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Key)), SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(signingCredentials: signingCredentital,
                expires: DateTime.UtcNow.AddHours(_jwtOptions.TokenLifetimeHours),
                claims: claims.ToArray(),
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience
                );
            var tokenValue = new JwtSecurityTokenHandler().WriteToken(token);
            return tokenValue;
        }
        public string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }
    }
}
