using System.Threading.Tasks;
using Application.Common.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.Extensions.Logging;
using System;
using System.Security.Cryptography;

namespace Infrastructure.Authentication
{
    public class TokenService : ITokenService
    {
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly ILogger<TokenService> _logger;

        public TokenService(IJwtTokenGenerator jwtTokenGenerator, ILogger<TokenService> logger)
        {
            _jwtTokenGenerator = jwtTokenGenerator;
            _logger = logger;
        }

        public Task<string> CreateTokenAsync(User user)
        {
            _logger.LogInformation("Creating authentication token for user: {Username}", user.Username);
            var token = _jwtTokenGenerator.GenerateToken(user);
            return Task.FromResult(token);
        }

        public Task<bool> ValidatePasswordAsync(User user, string password)
        {
            _logger.LogInformation("Validating password for user: {Username}", user.Username);
            
            // In a real application, you should use a proper password hasher
            // This is a simplified example
            var isValid = (user.PasswordHash == password);
            
            if (!isValid)
            {
                _logger.LogWarning("Invalid password attempt for user: {Username}", user.Username);
            }
            
            return Task.FromResult(isValid);
        }

        // Helper method to hash passwords
        private string HashPassword(string password)
        {
            byte[] salt = new byte[128 / 8];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 256 / 8));

            return hashed;
        }
    }
}
