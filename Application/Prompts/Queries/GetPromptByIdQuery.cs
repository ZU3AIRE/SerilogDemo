using System;
using System.Collections.Generic;
using Domain.Entities;
using MediatR;

namespace Application.Prompts.Queries
{
    public class GetPromptByIdQuery : IRequest<Prompt>
    {
        public Guid Id { get; set; }
    }
}
