using FluentValidation;
using FluentValidation.Validators;
using OnePlay.Application.Playlist.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Playlist.Validators
{
    public class AddSongsToPlaylistValidator: AbstractValidator<AddSongsToPlaylistCommand>
    {
        public AddSongsToPlaylistValidator() {
            RuleFor(x => x.PlaylistId).NotEmpty().WithMessage("Не указан PlaylistId");
            RuleFor(x => x.Songs).NotEmpty().WithMessage("Список Songs не может быть пустым");
        }
    }
}
