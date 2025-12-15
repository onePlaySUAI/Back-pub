using FluentValidation;
using OnePlay.Application.Spotify.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Spotify.Validators
{
    public class GetSpotifyTokenValidator : AbstractValidator<GetSpotifyTokenCommand>
    {
        GetSpotifyTokenValidator()
        {
            RuleFor(x => x.userId).NotEmpty().WithMessage("Не указан userId");
            RuleFor(x => x.publicId).NotEmpty().WithMessage("Не указан publicId");
        }
    }
}
