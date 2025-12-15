using FluentValidation;
using OnePlay.Application.Playlist.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Playlist.Validators
{
    public class UpdatePlaylistNameValidator: AbstractValidator<UpdatePlaylistNameCommand>
    {
        public UpdatePlaylistNameValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id плейлиста должен быть больше нуля");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Имя плейлиста не может быть пустым");
            RuleFor(x => x.Name).MaximumLength(100).WithMessage("Имя плейлиста не может превышать 100 символов");
        }
    }
}
