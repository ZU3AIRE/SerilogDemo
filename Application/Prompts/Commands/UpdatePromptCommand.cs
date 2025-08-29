using System;
using MediatR;

namespace Application.Prompts.Commands
{
    public class UpdatePromptCommand : IRequest
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
    }
}
