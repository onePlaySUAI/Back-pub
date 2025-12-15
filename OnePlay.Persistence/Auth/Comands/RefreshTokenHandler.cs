using MediatR;
using OnePlay.Application.Auth.Dtos;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Domain.Stores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Auth.Comands
{
    public record RefreshTokenCommand(string refreshToken) : IRequest<AuthResultDto>;
    public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, AuthResultDto>
    {
        private readonly IUserRepository _users;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        public RefreshTokenHandler(IUserRepository users, IJwtTokenGenerator jwt)
        {
            _users = users;
            _jwtTokenGenerator = jwt;
        }
        public async Task<AuthResultDto> Handle(RefreshTokenCommand request, CancellationToken ct)
        {
            var user = await _users.getByRefreshToken(request.refreshToken);
            if( user == null)
            {
                throw new Exception("Invalid refresh token");
            }
            var token = _jwtTokenGenerator.GenerateJwtToken(user);
            var refreshToken = _jwtTokenGenerator.GenerateRefreshToken();
            await _users.SetRefreshTokenbyId(user.Id, refreshToken);
            return new AuthResultDto() { token = token, UserId = user.Id, UserName = user.Name, refreshToken = refreshToken };
        }
    }
}
