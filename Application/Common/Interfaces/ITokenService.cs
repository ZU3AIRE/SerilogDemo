using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Common.Interfaces
{
    public interface ITokenService
    {
        Task<string> CreateTokenAsync(User user);
        Task<bool> ValidatePasswordAsync(User user, string password);
    }
}
