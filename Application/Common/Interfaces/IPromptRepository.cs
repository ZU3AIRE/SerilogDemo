using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Common.Interfaces
{
    public interface IPromptRepository
    {
        Task<Prompt> GetByIdAsync(Guid id);
        Task<IEnumerable<Prompt>> GetAllAsync();
        Task<Prompt> AddAsync(Prompt prompt);
        Task UpdateAsync(Prompt prompt);
        Task DeleteAsync(Guid id);
    }
}
