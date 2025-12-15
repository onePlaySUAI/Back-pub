using FluentValidation;
using OnePlay.Application.Playlist.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Playlist.Validators
{
    public class DeletePlaylistValidator: AbstractValidator<DeletePlaylistCommand>
    {
        public DeletePlaylistValidator()
        {
                RuleFor(x => x.PlaylistId).NotEmpty().WithMessage("PlaylistId не может быть пустым");
        }
    }
}
