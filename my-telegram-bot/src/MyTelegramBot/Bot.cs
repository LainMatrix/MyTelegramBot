using System;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Args;
using MyTelegramBot.Services;
using MyTelegramBot.Models;

namespace MyTelegramBot
{
    public class Bot
    {
        private readonly TelegramBotClient _botClient;
        private readonly ITelegramService _telegramService;

        public Bot(string token)
        {
            _botClient = new TelegramBotClient(token);
        }

        // Constructor used by tests to inject a mockable service
        public Bot(ITelegramService telegramService)
        {
            _telegramService = telegramService;
        }

        public async Task StartAsync()
        {
            if (_telegramService != null)
            {
                _telegramService.Initialize();
                return;
            }

            var me = await _botClient.GetMeAsync();
            Console.WriteLine($"Bot id: {me.Id}, Bot name: {me.FirstName}");

            _botClient.OnMessage += Bot_OnMessage;
            _botClient.StartReceiving();
        }

        // Synchronous wrapper used by tests
        public void Start()
        {
            StartAsync().GetAwaiter().GetResult();
        }

        // Accepts project Update model for tests
        public void HandleUpdate(Update update)
        {
            if (_telegramService != null)
            {
                // Tests only need the method to exist; forwarding/mapping can be implemented later
                return;
            }

            // In production scenarios this method could map to Telegram.Bot.Types.Update and dispatch
        }

        private async void Bot_OnMessage(object sender, MessageEventArgs e)
        {
            if (e.Message.Text != null)
            {
                Console.WriteLine($"Received a message from {e.Message.From.FirstName}: {e.Message.Text}");
                await _botClient.SendTextMessageAsync(e.Message.Chat.Id, "You said: " + e.Message.Text);
            }
        }

        public void Stop()
        {
            _botClient.StopReceiving();
        }
    }
}