using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Prompts.Commands
{
    public class CreatePromptCommandHandler : IRequestHandler<CreatePromptCommand, Prompt>
    {
        private readonly IPromptRepository _promptRepository;
        private readonly ILogger<CreatePromptCommandHandler> _logger;

        public CreatePromptCommandHandler(IPromptRepository promptRepository, ILogger<CreatePromptCommandHandler> logger)
        {
            _promptRepository = promptRepository;
            _logger = logger;
        }

        public async Task<Prompt> Handle(CreatePromptCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Handling CreatePromptCommand for prompt with title: {PromptTitle}", request.Title);
            
            var prompt = new Prompt
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Content = request.Content,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = request.CreatedBy
            };

            await _promptRepository.AddAsync(prompt);
            
            _logger.LogInformation("Created new prompt with ID: {PromptId}", prompt.Id);
            
            return prompt;
        }
    }
}
