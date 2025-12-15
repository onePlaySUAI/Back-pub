using FluentValidation;
using OnePlay.Application.Spotify.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Spotify.Validators
{
    public class GetSpotifyAuthStatusValidator : AbstractValidator<GetSpotifyAuthStatusCommand>
    {
        public GetSpotifyAuthStatusValidator()
        {
            RuleFor(x => x.sessionId).NotEmpty().WithMessage("Не указан sessionId");
            RuleFor(x => x.userId).NotEmpty().WithMessage("Не указан userId");
        }
    }
}
