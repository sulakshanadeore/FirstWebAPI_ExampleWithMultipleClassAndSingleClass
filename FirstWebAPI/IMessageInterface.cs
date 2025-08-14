namespace FirstWebAPI
{
    public interface IMessageService
    {

        string SendMessage(string message);
    }


    public class TelegramMessage : IMessageService
    {
        public string SendMessage(string message)
        {
            return $"Telegram sent with message {message}";
        }
    }

    public class WhatsAppMessage : IMessageService
    {
        public string SendMessage(string message)
        {
            return $"Whats App sent with message {message}";
        }
    }

    public class SendEmail : IMessageService
    {
        public string SendMessage(string message)
        {
            return $"Email sent with message {message}";
        }
    }

    public class SendSms : IMessageService
    {
        public string SendMessage(string message)
        {
            return $"SMS sent with message {message}";
        }
    }


}
