using System.Collections.Generic;
using Domain.Entities;
using MediatR;

namespace Application.Prompts.Queries
{
    public class GetAllPromptsQuery : IRequest<IEnumerable<Prompt>>
    {
    }
}
