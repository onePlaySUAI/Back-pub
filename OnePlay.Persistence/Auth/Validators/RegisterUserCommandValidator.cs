using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using OnePlay.Application.Auth.Comands;

namespace OnePlay.Application.Auth.Validators
{
    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator()
        {
            RuleFor(x => x.name).NotEmpty().WithMessage("Не указан name");
            RuleFor(x => x.password).NotEmpty().WithMessage("Не указан пароль");
            RuleFor(x => x.verifyPassword).NotEmpty().WithMessage("Не указано подтверждение пароля");
            RuleFor(x => x.verifyPassword).Equal(x => x.password).WithMessage("Пароли не совпадают");
        }
    }
}
