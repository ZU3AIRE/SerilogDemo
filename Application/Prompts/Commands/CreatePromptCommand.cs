using System;
using Domain.Entities;
using MediatR;

namespace Application.Prompts.Commands
{
    public class CreatePromptCommand : IRequest<Prompt>
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string CreatedBy { get; set; }
    }
}
