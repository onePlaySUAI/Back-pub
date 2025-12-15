using System.Reflection.Metadata.Ecma335;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnePlay.Application.Auth.Comands;
using OnePlay.Application.Auth.Dtos;
using OnePlay.Infrastructure.Auth;

namespace OnePlay.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly JwtCookieService _jwtCookieService;

        public AuthController(IMediator mediator, JwtCookieService jwtCookieService)
        {
            _mediator = mediator;
            _jwtCookieService = jwtCookieService;
        }
        /// <summary>
        /// вход
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost("login")]
        public async Task<ActionResult<AuthResultDto>> Login([FromBody] LoginUserCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);
                _jwtCookieService.setTokenToCookie(HttpContext, result.token);
                return Ok(result);
        }
            catch(Exception e)
            {
                return BadRequest(e.Message);
    }
}
        /// <summary>
        /// выход
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("logout")]
        public ActionResult Logout()
        {
            _jwtCookieService.removeTokenFromCookie(HttpContext);
            return Ok();
        }
        /// <summary>
        /// регистрация
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost("register")]
        public  async Task<ActionResult<AuthResultDto>> Register([FromBody] RegisterUserCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);
                var loginResult = await _mediator.Send(new LoginUserCommand(command.name, command.password));
                _jwtCookieService.setTokenToCookie(HttpContext, loginResult.token);
                return Ok(loginResult);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        /// <summary>
        /// регистрация
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost("refreshToken")]
        public async Task<ActionResult<AuthResultDto>> RefreshToken([FromBody] RefreshTokenCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);
                _jwtCookieService.setTokenToCookie(HttpContext, result.token);
                return Ok(result);
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
                
        }
    }
}
