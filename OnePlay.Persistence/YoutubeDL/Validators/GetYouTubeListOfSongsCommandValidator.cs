using FluentValidation;
using OnePlay.Application.YoutubeDL.Comands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.YoutubeDL.Validators
{
    public class GetYouTubeListOfSongsCommandValidator : AbstractValidator<GetYouTubeListOfSongsCommand>
    {
        public GetYouTubeListOfSongsCommandValidator()
        {
            RuleFor(x => x.query).NotEmpty().WithMessage("Не указан query");
            RuleFor(x => x.size).GreaterThan(0).WithMessage("Размер должен быть больше 0");
            RuleFor(x => x.size).LessThanOrEqualTo(50).WithMessage("Размер должен быть меньше или равен 50");
        }
    }
}
