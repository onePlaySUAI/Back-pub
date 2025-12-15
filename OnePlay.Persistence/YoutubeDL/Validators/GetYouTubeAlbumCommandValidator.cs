using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using OnePlay.Application.YoutubeDL.Comands;

namespace OnePlay.Application.YoutubeDL.Validators
{
    public class GetYouTubeAlbumCommandValidator: AbstractValidator<GetYouTubeAlbumCommand>
    {
        public GetYouTubeAlbumCommandValidator()
        {
            RuleFor(x => x.query).NotEmpty().WithMessage("Не указан query");
        }
    }
}
