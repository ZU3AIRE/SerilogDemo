using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Authentication.Commands
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, User>
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<RegisterCommandHandler> _logger;

        public RegisterCommandHandler(IUserRepository userRepository, ILogger<RegisterCommandHandler> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<User> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Handling RegisterCommand for user: {Username}", request.Username);
            
            // Check if username already exists
            var existingUserByUsername = await _userRepository.GetByUsernameAsync(request.Username);
            if (existingUserByUsername != null)
            {
                _logger.LogWarning("Username already exists during registration: {Username}", request.Username);
                throw new Exception("Username already exists");
            }

            // Check if email already exists
            var existingUserByEmail = await _userRepository.GetByEmailAsync(request.Email);
            if (existingUserByEmail != null)
            {
                _logger.LogWarning("Email already exists during registration: {Email}", request.Email);
                throw new Exception("Email already exists");
            }

            // In a real application, you should hash the password
            // This is a simplified example
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = request.Username,
                Email = request.Email,
                PasswordHash = request.Password, // Should be hashed in a real application
                Role = request.Role,
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepository.AddAsync(user);
            
            _logger.LogInformation("User {Username} registered successfully with ID: {UserId}", request.Username, createdUser.Id);
            
            return createdUser;
        }
    }
}
