using System.Threading.Tasks;
using Application.Authentication.Commands;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IMediator mediator, ILogger<AuthController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<string>> Login(LoginCommand command)
        {
            _logger.LogInformation("Login attempt for user: {Username}", command.Username);
            
            try
            {
                var token = await _mediator.Send(command);
                return Ok(new { Token = token });
            }
            catch (System.Exception ex)
            {
                _logger.LogWarning(ex, "Login failed for user: {Username}", command.Username);
                return Unauthorized(ex.Message);
            }
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<User>> Register(RegisterCommand command)
        {
            _logger.LogInformation("Registration attempt for user: {Username}", command.Username);
            
            try
            {
                var user = await _mediator.Send(command);
                return Ok(new
                {
                    user.Id,
                    user.Username,
                    user.Email,
                    user.Role,
                    user.CreatedAt
                });
            }
            catch (System.Exception ex)
            {
                _logger.LogWarning(ex, "Registration failed for user: {Username}", command.Username);
                return BadRequest(ex.Message);
            }
        }
    }
}
