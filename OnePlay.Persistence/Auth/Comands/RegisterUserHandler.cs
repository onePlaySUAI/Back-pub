using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using OnePlay.Application.Auth.Dtos;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Domain.Models.Auth;
using OnePlay.Domain.Stores;

namespace OnePlay.Application.Auth.Comands
{
    public record RegisterUserCommand(string name, string password, string verifyPassword) : IRequest<int>;
    public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, int>
    {
        private readonly IUserRepository _users;
        private readonly IPasswordHasher _passwordHasher;
        public RegisterUserHandler(IUserRepository users, IPasswordHasher passwordHasher)
        {
            _users = users;
            _passwordHasher = passwordHasher;
        }
        public async Task<int> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            if(await _users.getByName(request.name)!=null)
                throw new UnauthorizedAccessException("Invalid credential");
            
            var user = new User() {Name=request.name,HashPassword=_passwordHasher.Generate(request.password), Roles = [] };
            await _users.Create(user);
            //user = await _users.getByName(request.name);
            return user.Id;
        }
    }
}
