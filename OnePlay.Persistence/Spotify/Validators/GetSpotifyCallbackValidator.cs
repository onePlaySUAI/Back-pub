using FluentValidation;
using OnePlay.Application.Spotify.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Spotify.Validators
{
    public class GetSpotifyCallbackValidator : AbstractValidator<GetSpotifyCallbackCommand>
    {
        public GetSpotifyCallbackValidator()
        {
            RuleFor(x => x.code).NotEmpty().WithMessage("Не указан code");
            RuleFor(x => x.state).NotEmpty().WithMessage("Не указан state");
        }
    }
}
