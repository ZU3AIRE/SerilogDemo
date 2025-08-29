using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Prompts.Queries
{
    public class GetAllPromptsQueryHandler : IRequestHandler<GetAllPromptsQuery, IEnumerable<Prompt>>
    {
        private readonly IPromptRepository _promptRepository;
        private readonly ILogger<GetAllPromptsQueryHandler> _logger;

        public GetAllPromptsQueryHandler(IPromptRepository promptRepository, ILogger<GetAllPromptsQueryHandler> logger)
        {
            _promptRepository = promptRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<Prompt>> Handle(GetAllPromptsQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Handling GetAllPromptsQuery");
            return await _promptRepository.GetAllAsync();
        }
    }
}
