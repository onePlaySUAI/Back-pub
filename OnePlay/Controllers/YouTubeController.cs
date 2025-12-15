using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnePlay.Application.Auth.Comands;
using OnePlay.Application.Auth.Dtos;
using OnePlay.Application.Playlist.DTOs;
using OnePlay.Application.YoutubeDL.Comands;
using OnePlay.Application.YoutubeDL.DTOs;
using OnePlay.Domain.Models;

namespace OnePlay.WebApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class YouTubeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public YouTubeController(IMediator mediator) 
        {
            _mediator = mediator;
        }

        [HttpGet("getSongByQuery")]
        public async Task<ActionResult<YoutubeSongDto>> GetSongByQuery(string query, bool isSafary = false)
        {
            try {
            var command = new GetYouTubeSongCommand(query, isSafary);
            var res = await _mediator.Send(command);
            return Ok(res);
        }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet("getListOfSongsByQuery")]
        public async Task<ActionResult<List<YoutubeSongDto>>> GetListOfSongByQuery(string query, int size=10)
        {
            try {
            var command = new GetYouTubeListOfSongsCommand(query, size);
            var res = await _mediator.Send(command);
            return Ok(res);
        }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpGet("getStreamByYouTubeId")]
        public async Task<ActionResult<List<YoutubeSongDto>>> GetStreamByYouTubeId(string youtubeId, bool IsSafary = false)
        {
            try {
            var command = new GetStreamByYoutubeIdCommand(youtubeId, IsSafary);
            var res = await _mediator.Send(command);
            return Ok(res);
        }
            catch(Exception e)
            {
                return BadRequest(e.Message);
    }
}
        [HttpGet("getAlbumByQuery")]
        public async Task<ActionResult<PlayListWithFullSongsDto>> GetPlayListByQuery(string query)
        {
            try {
            var command = new GetYouTubeAlbumCommand(query);
            var res = await _mediator.Send(command);
            return Ok(res);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}
