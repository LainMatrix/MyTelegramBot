using System.Threading.Tasks;
using Telegram.Bot.Types;

namespace MyTelegramBot.Services
{
    public interface ITelegramService
    {
        void Initialize();
        Task SendMessageAsync(long chatId, string message);
        Task HandleUpdateAsync(Update update);
    }
}
