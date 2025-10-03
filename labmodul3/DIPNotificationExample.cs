using System;

namespace hwmodul3
{
    // --- Абстракция (контракт для всех способов отправки уведомлений) ---
    public interface IMessageSender
    {
        void SendMessage(string message);
    }

    // --- Реализации интерфейса ---
    public class EmailService : IMessageSender
    {
        public void SendMessage(string message)
        {
            Console.WriteLine($"Отправка Email: {message}");
        }
    }

    public class SmsService : IMessageSender
    {
        public void SendMessage(string message)
        {
            Console.WriteLine($"Отправка SMS: {message}");
        }
    }

    public class PushNotificationService : IMessageSender
    {
        public void SendMessage(string message)
        {
            Console.WriteLine($"Отправка Push-уведомления: {message}");
        }
    }

    // --- Класс Notification зависит от абстракции ---
    public class Notification
    {
        private readonly IMessageSender _messageSender;

        // Инъекция зависимости через конструктор
        public Notification(IMessageSender messageSender)
        {
            _messageSender = messageSender;
        }

        public void Send(string message)
        {
            _messageSender.SendMessage(message);
        }
    }

    // --- Пример использования ---
    public static class DIPNotificationExample
    {
        public static void Run()
        {
            // Можно подставить любую реализацию без изменения класса Notification
            Notification emailNotification = new Notification(new EmailService());
            emailNotification.Send("Добро пожаловать!");

            Notification smsNotification = new Notification(new SmsService());
            smsNotification.Send("Ваш код подтверждения: 1234");

            Notification pushNotification = new Notification(new PushNotificationService());
            pushNotification.Send("У вас новое сообщение в приложении");
        }
    }
}

