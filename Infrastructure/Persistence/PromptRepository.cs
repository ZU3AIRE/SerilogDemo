using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence
{
    public class PromptRepository : IPromptRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PromptRepository> _logger;

        public PromptRepository(ApplicationDbContext context, ILogger<PromptRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Prompt> GetByIdAsync(Guid id)
        {
            _logger.LogInformation("Getting prompt with ID: {PromptId}", id);
            return await _context.Prompts.FindAsync(id);
        }

        public async Task<IEnumerable<Prompt>> GetAllAsync()
        {
            _logger.LogInformation("Getting all prompts");
            return await _context.Prompts.ToListAsync();
        }

        public async Task<Prompt> AddAsync(Prompt prompt)
        {
            _logger.LogInformation("Adding new prompt with Title: {PromptTitle}", prompt.Title);
            await _context.Prompts.AddAsync(prompt);
            await _context.SaveChangesAsync();
            return prompt;
        }

        public async Task UpdateAsync(Prompt prompt)
        {
            _logger.LogInformation("Updating prompt with ID: {PromptId}", prompt.Id);
            _context.Prompts.Update(prompt);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            _logger.LogInformation("Deleting prompt with ID: {PromptId}", id);
            var prompt = await _context.Prompts.FindAsync(id);
            if (prompt != null)
            {
                _context.Prompts.Remove(prompt);
                await _context.SaveChangesAsync();
            }
        }
    }
}
