using System;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("--- Гибкая система уведомлений ---");
        Console.Write("Какой тип уведомлений использовать? (email/sms): ");
        
        string input = Console.ReadLine()?.ToLower().Trim();

       
        NotificationServiceFactory factory;

        if (input == "email")
        {
            factory = new EmailNotificationFactory();
            Console.WriteLine("Создана фабрика для Email.");
        }
        else if (input == "sms")
        {
            factory = new SmsNotificationFactory();
            Console.WriteLine("Создана фабрика для SMS.");
        }
        else
        {
            Console.WriteLine("Ошибка: тип не распознан.");
            return;
        }

        Console.WriteLine("Отправляем уведомление...");

        
        IMessageSender sender = factory.CreateSender();
        sender.Send("Ваш заказ #123 успешно оформлен.");

        Console.WriteLine("------------------------------------");
        Console.ReadKey();
    }
}