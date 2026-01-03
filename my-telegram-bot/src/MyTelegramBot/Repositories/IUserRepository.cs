using System.Threading.Tasks;
using MyTelegramBot.Models;

namespace MyTelegramBot.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetUserAsync(long userId);
        Task AddUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(long userId);
    }
}