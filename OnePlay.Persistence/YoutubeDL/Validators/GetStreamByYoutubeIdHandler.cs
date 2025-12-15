using FluentValidation;
using OnePlay.Application.YoutubeDL.Comands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.YoutubeDL.Validators
{
    public class GetStreamByYoutubeIdValidator : AbstractValidator<GetStreamByYoutubeIdCommand>
    {
        public GetStreamByYoutubeIdValidator()
        {
            RuleFor(x => x.youtubeId).NotEmpty().WithMessage("Не указан youtubeId");
        }
    }
}
