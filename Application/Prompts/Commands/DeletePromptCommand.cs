using System;
using MediatR;

namespace Application.Prompts.Commands
{
    public class DeletePromptCommand : IRequest
    {
        public Guid Id { get; set; }
    }
}
