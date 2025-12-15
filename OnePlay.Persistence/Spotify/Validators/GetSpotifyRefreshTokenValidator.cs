using FluentValidation;
using OnePlay.Application.Spotify.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Spotify.Validators
{
    public class GetSpotifyRefreshTokenValidator : AbstractValidator<GetSpotifyRefreshTokenCommand>
    {
        public GetSpotifyRefreshTokenValidator()
        {
            RuleFor(x => x.userId).NotEmpty().WithMessage("Не указан userId");
        }
    }
}
