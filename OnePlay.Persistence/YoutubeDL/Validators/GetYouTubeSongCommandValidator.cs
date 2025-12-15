using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using OnePlay.Application.Auth.Comands;
using OnePlay.Application.YoutubeDL.Comands;
using OnePlay.Domain.Models;

namespace OnePlay.Application.YoutubeDL.Validators
{
    public class GetYouTubeSongCommandValidator : AbstractValidator<GetYouTubeSongCommand>
    {
        public GetYouTubeSongCommandValidator()
        {
            RuleFor(x => x.query).NotEmpty().WithMessage("Не указан query");
        }
    }
}
