using FluentValidation;
using OnePlay.Application.Spotify.Commands;
using OnePlay.Application.YoutubeDL.Comands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Spotify.Validators
{
    public class GetAuthorizeUrlValidator : AbstractValidator<GetAuthorizeUrlCommand>
    {
        public GetAuthorizeUrlValidator() {
            RuleFor(x => x.url).NotEmpty().WithMessage("Не указан url");
            RuleFor(x => x.url).Must(uri => Uri.IsWellFormedUriString(uri, UriKind.Absolute)).WithMessage("Некорректный url");
        }
    }
}
