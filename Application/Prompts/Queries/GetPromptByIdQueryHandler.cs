using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Prompts.Queries
{
    public class GetPromptByIdQueryHandler : IRequestHandler<GetPromptByIdQuery, Prompt>
    {
        private readonly IPromptRepository _promptRepository;
        private readonly ILogger<GetPromptByIdQueryHandler> _logger;

        public GetPromptByIdQueryHandler(IPromptRepository promptRepository, ILogger<GetPromptByIdQueryHandler> logger)
        {
            _promptRepository = promptRepository;
            _logger = logger;
        }

        public async Task<Prompt> Handle(GetPromptByIdQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Handling GetPromptByIdQuery for ID: {PromptId}", request.Id);
            var prompt = await _promptRepository.GetByIdAsync(request.Id);
            
            if (prompt == null)
            {
                _logger.LogWarning("Prompt with ID: {PromptId} not found", request.Id);
                throw new Exception($"Prompt with ID {request.Id} not found");
            }
            
            return prompt;
        }
    }
}
