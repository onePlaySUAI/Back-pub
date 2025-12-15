using FluentValidation;
using OnePlay.Application.Playlist.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Playlist.Validators
{
    public class CreatePlaylistValidator: AbstractValidator<CreatePlaylistCommand>
    {
        public CreatePlaylistValidator()
        {
            RuleFor(x => x.playList.Name).NotEmpty().WithMessage("Не указано имя плейлиста");
        }
    }
}
