using Google.Apis.Http;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OnePlay.Application.Spotify.Commands;
using OnePlay.Domain.Models;
using OnePlay.Domain.Stores;
using OnePlay.Infrastructure.Auth;
using OnePlay.Infrastructure.Option;
using OnePlay.Infrastructure.Persistence.Services;
using OnePlay.Infrastructure.Persistence.Spotify;
using System.Collections.Concurrent;
using System.Net.Http;
using System.Text.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace OnePlay.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpotifyController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SpotifyController(
            IMediator mediator
            )
        {
            _mediator = mediator;
        }

        // 1. Мобильное приложение запрашивает URL для авторизации
        [HttpGet("authorize-url/{uri}")]
        [Authorize]
        public async Task<IActionResult> GetAuthorizeUrl(string uri)
        {

            var userId = User.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var command = new GetAuthorizeUrlCommand(uri, userId);
            try
            {
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        // 2. Spotify перенаправляет на этот endpoint
        [HttpGet("callback")]
        [AllowAnonymous]
        public async Task<IActionResult> CallbackGet(
            [FromQuery] string? code,
            [FromQuery] string? state,
            [FromQuery] string? error)
        {
            var command = new GetSpotifyCallbackCommand(code ?? "", state ?? "", error ?? "");
            try
            {
                var result = await _mediator.Send(command);
                return Content(result, "text/html");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        // 3. Мобильное приложение проверяет статус авторизации
        [HttpGet("auth-status/{sessionId}")]
        [Authorize]
        public async Task<IActionResult> GetAuthStatus(string sessionId)
        {
            var userId = User.FindFirst("userId")?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var command = new GetSpotifyAuthStatusCommand(sessionId, userId);

                try
            {
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        // 4. Получение токена из БД
        [HttpGet("token")]
        [Authorize]
        public async Task<IActionResult> GetToken()
        {
            var userId = User.FindFirst("userId")?.Value;

            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var publicId))
                return Unauthorized();

            var command = new GetSpotifyTokenCommand(userId, publicId);
            try
            {
                var result = await _mediator.Send(command);
                return Ok(new { accessToken = result});
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        // Обновление токена через refresh_token
        [HttpPost("refresh")]
        [Authorize]
        public async Task<IActionResult> RefreshToken()
        {
            var userId = User.FindFirst("userId")?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var command = new GetSpotifyRefreshTokenCommand(userId);
            try
            {
                var result = await _mediator.Send(command);
                if (result == true)
                {
                    var getTokenCommand = new GetSpotifyTokenCommand(userId, Guid.Parse(userId));
                    var newAccessToken = await _mediator.Send(getTokenCommand);
                    return Ok(new { accessToken = newAccessToken });
                }
               return BadRequest("Failed to refresh token");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}