using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnePlay.Application.Playlist;
using OnePlay.Application.Playlist.Commands;
using OnePlay.Application.Playlist.DTOs;
using OnePlay.Domain.Models;

namespace OnePlay.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlaylistController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PlaylistController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Создать новый плейлист
        /// </summary>
        [HttpPost("Create")]
        public async Task<ActionResult<PlayListWithFullSongsDto>> CreatePlaylist([FromBody] PlayListDto playList)
        {
            try {
            var command = new CreatePlaylistCommand(playList);
            var result = await _mediator.Send(command);
            return Ok(result);
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Обновить название плейлиста
        /// </summary>
        [HttpPut("UpdateName")]
        public async Task<ActionResult<PlayListWithFullSongsDto>> UpdatePlaylistName([FromQuery] int id, [FromQuery] string name)
        {
            try {
            var command = new UpdatePlaylistNameCommand(id, name);
            var result = await _mediator.Send(command);
            return Ok(result);
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Добавить песни в плейлист
        /// </summary>
        [HttpPost("{id}/AddSongs")]
        public async Task<ActionResult<PlayListWithFullSongsDto>> AddSongsToPlaylist(int id, [FromBody] List<PlaylistSong> songs)
        {
            try {
            var command = new AddSongsToPlaylistCommand(id, songs);
            var result = await _mediator.Send(command);
            return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Удалить песни из плейлиста
        /// </summary>
        [HttpDelete("{id}/RemoveSongs")]
        public async Task<ActionResult<PlayListWithFullSongsDto>> RemoveSongsFromPlaylist(int id, [FromBody] List<Guid> songLocalIds)
        {
            try {
            var command = new RemoveSongsFromPlaylistCommand(id, songLocalIds);
            var result = await _mediator.Send(command);
            return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Удалить плейлист
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePlaylist(int id)
        {
            try {
            var command = new DeletePlaylistCommand(id);
            await _mediator.Send(command);
            return NoContent();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Получить плейлист по ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<PlayListWithFullSongsDto>> GetPlaylistById(int id)
        {
            try {
            var query = new GetPlaylistByIdQuery(id);
            var result = await _mediator.Send(query);
            return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
