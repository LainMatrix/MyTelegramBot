using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace MyTelegramBot.Services
{
    public class TelegramService : ITelegramService
    {
        private readonly ITelegramBotClient _botClient;

        public TelegramService(ITelegramBotClient botClient)
        {
            _botClient = botClient;
        }

        public void Initialize()
        {
            // Optional initialization logic for the Telegram client
        }

        public async Task SendMessageAsync(long chatId, string message)
        {
            await _botClient.SendTextMessageAsync(chatId, message);
        }

        public async Task HandleUpdateAsync(Update update)
        {
            // Logic to handle incoming updates
        }
    }
}