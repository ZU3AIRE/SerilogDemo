using System.Threading;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Authentication.Commands
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, string>
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly ILogger<LoginCommandHandler> _logger;

        public LoginCommandHandler(
            IUserRepository userRepository, 
            ITokenService tokenService, 
            ILogger<LoginCommandHandler> logger)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
            _logger = logger;
        }

        public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Handling LoginCommand for user: {Username}", request.Username);
            
            var user = await _userRepository.GetByUsernameAsync(request.Username);
            
            if (user == null)
            {
                _logger.LogWarning("User not found during login attempt: {Username}", request.Username);
                throw new System.Exception("Invalid username or password");
            }

            var isValidPassword = await _tokenService.ValidatePasswordAsync(user, request.Password);
            
            if (!isValidPassword)
            {
                _logger.LogWarning("Invalid password during login attempt for user: {Username}", request.Username);
                throw new System.Exception("Invalid username or password");
            }

            _logger.LogInformation("User {Username} authenticated successfully", request.Username);
            
            return await _tokenService.CreateTokenAsync(user);
        }
    }
}
