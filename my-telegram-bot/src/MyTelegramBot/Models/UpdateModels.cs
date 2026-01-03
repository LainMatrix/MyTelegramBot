using System;

namespace MyTelegramBot.Models
{
    public class Update
    {
        public long UpdateId { get; set; }
        public Message Message { get; set; }
        public InlineQuery InlineQuery { get; set; }
        // Add other update types as needed
    }

    public class Message
    {
        public long MessageId { get; set; }
        public User From { get; set; }
        public Chat Chat { get; set; }
        public DateTime Date { get; set; }
        public string Text { get; set; }
        // Add other message properties as needed
    }

    public class InlineQuery
    {
        public string Id { get; set; }
        public User From { get; set; }
        public string Query { get; set; }
        public string Offset { get; set; }
        // Add other inline query properties as needed
    }

    public class User
    {
        public long Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool IsBot { get; set; }
        // Add other user properties as needed
    }

    public class Chat
    {
        public long Id { get; set; }
        public string Type { get; set; }
        // Add other chat properties as needed
    }
}