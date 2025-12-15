using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using OnePlay.Application.Auth.Comands;

namespace OnePlay.Application.Auth.Validators
{
    public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
    {
        public LoginUserCommandValidator()
        {
            RuleFor(x => x.name).NotEmpty().WithMessage("Не указан name");
            RuleFor(x => x.password).NotEmpty().WithMessage("Не указан пароль");
        }
    }
}
