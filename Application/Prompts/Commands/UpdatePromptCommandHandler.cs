using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Prompts.Commands
{
    public class UpdatePromptCommandHandler : IRequestHandler<UpdatePromptCommand>
    {
        private readonly IPromptRepository _promptRepository;
        private readonly ILogger<UpdatePromptCommandHandler> _logger;

        public UpdatePromptCommandHandler(IPromptRepository promptRepository, ILogger<UpdatePromptCommandHandler> logger)
        {
            _promptRepository = promptRepository;
            _logger = logger;
        }

        public async Task Handle(UpdatePromptCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Handling UpdatePromptCommand for prompt with ID: {PromptId}", request.Id);
            
            var prompt = await _promptRepository.GetByIdAsync(request.Id);
            
            if (prompt == null)
            {
                _logger.LogWarning("Prompt with ID: {PromptId} not found during update", request.Id);
                throw new Exception($"Prompt with ID {request.Id} not found");
            }

            prompt.Title = request.Title;
            prompt.Content = request.Content;

            await _promptRepository.UpdateAsync(prompt);
            
            _logger.LogInformation("Updated prompt with ID: {PromptId}", prompt.Id);
        }
    }
}
