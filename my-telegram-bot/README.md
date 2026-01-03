# My Telegram Bot

This project is a Telegram bot built using .NET. It interacts with the Telegram API to send and receive messages, handle updates, and manage user data.

## Features

- Handles incoming updates from Telegram via webhooks.
- Sends messages to users.
- Processes different types of updates, including messages and inline queries.
- Configurable settings for production and development environments.

## Getting Started

### Prerequisites

- .NET SDK (version 6.0 or later)
- A Telegram bot token (create a bot using [BotFather](https://core.telegram.org/bots#botfather))
- Docker (optional, for containerization)

### Installation

1. Clone the repository:
   ```
   git clone <repository-url>
   cd my-telegram-bot
   ```

2. Restore the dependencies:
   ```
   dotnet restore src/MyTelegramBot/MyTelegramBot.csproj
   ```

3. Configure your bot token and webhook URL in `src/MyTelegramBot/appsettings.json`.

### Running the Bot

To run the bot locally, use the following command:
```
dotnet run --project src/MyTelegramBot/MyTelegramBot.csproj
```

### Running with Docker

To build and run the application using Docker, execute:
```
docker-compose up --build
```

### Running Tests

To run the unit tests, use:
```
dotnet test src/MyTelegramBot.Tests/MyTelegramBot.Tests.csproj
```

## Contributing

Contributions are welcome! Please open an issue or submit a pull request for any enhancements or bug fixes.

## License

This project is licensed under the MIT License. See the LICENSE file for details.