using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using OnePlay.Application.Auth.Dtos;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Domain.Stores;

namespace OnePlay.Application.Auth.Comands
{
    public record LoginUserCommand(string name, string password) : IRequest<AuthResultDto>;
    public class LoginUserHandler: IRequestHandler<LoginUserCommand,AuthResultDto>
    {
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IUserRepository _users;
        private readonly IPasswordHasher _passwordHasher;

        public LoginUserHandler(IUserRepository users, IJwtTokenGenerator jwt, IPasswordHasher passwordHasher)
        {
            _jwtTokenGenerator = jwt;
            _users = users;
            _passwordHasher = passwordHasher;
        }

        public async Task<AuthResultDto> Handle(LoginUserCommand request, CancellationToken ct)
        {
            var user = await _users.getByName(request.name);
            if (user == null || !_passwordHasher.Verify(request.password,user.HashPassword))
                throw new UnauthorizedAccessException("Invalid credential");

            var token = _jwtTokenGenerator.GenerateJwtToken(user);
            var refreshToken = _jwtTokenGenerator.GenerateRefreshToken();
            await _users.SetRefreshTokenbyId(user.Id, refreshToken);
            return new AuthResultDto() { token = token, UserId=user.Id, UserName=user.Name, refreshToken = refreshToken };
        }
    }
}
