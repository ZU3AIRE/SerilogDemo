using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Prompts.Commands
{
    public class DeletePromptCommandHandler : IRequestHandler<DeletePromptCommand>
    {
        private readonly IPromptRepository _promptRepository;
        private readonly ILogger<DeletePromptCommandHandler> _logger;

        public DeletePromptCommandHandler(IPromptRepository promptRepository, ILogger<DeletePromptCommandHandler> logger)
        {
            _promptRepository = promptRepository;
            _logger = logger;
        }

        public async Task Handle(DeletePromptCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Handling DeletePromptCommand for prompt with ID: {PromptId}", request.Id);
            
            var prompt = await _promptRepository.GetByIdAsync(request.Id);
            
            if (prompt == null)
            {
                _logger.LogWarning("Prompt with ID: {PromptId} not found during deletion", request.Id);
                throw new Exception($"Prompt with ID {request.Id} not found");
            }

            await _promptRepository.DeleteAsync(request.Id);
            
            _logger.LogInformation("Deleted prompt with ID: {PromptId}", prompt.Id);
        }
    }
}
