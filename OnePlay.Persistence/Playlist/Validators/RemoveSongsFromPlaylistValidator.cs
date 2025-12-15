using FluentValidation;
using OnePlay.Application.Playlist.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Playlist.Validators
{
    public class RemoveSongsFromPlaylistValidator: AbstractValidator<RemoveSongsFromPlaylistCommand>
    {
        public RemoveSongsFromPlaylistValidator()
        {
            RuleFor(x => x.PlaylistId).GreaterThan(0).WithMessage("Идентификатор плейлиста должен быть больше нуля");
            RuleFor(x => x.SongLocalIds).NotEmpty().WithMessage("Список идентификаторов песен не должен быть пустым");
        }
    }
}
