using FluentValidation;
using OnePlay.Application.Playlist.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Playlist.Validators
{
    public class GetPlaylistByIdValidator: AbstractValidator<GetPlaylistByIdQuery>
    {
        public GetPlaylistByIdValidator()
        {
            RuleFor(x => x.PlaylistId).GreaterThan(0).WithMessage("Идентификатор плейлиста должен быть больше нуля");
        }
    }
}
