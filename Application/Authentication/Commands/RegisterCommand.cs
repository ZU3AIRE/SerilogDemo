using System;
using Domain.Entities;
using MediatR;

namespace Application.Authentication.Commands
{
    public class RegisterCommand : IRequest<User>
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } = "User"; // Default role
    }
}
