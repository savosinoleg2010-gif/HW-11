public class EmailNotificationFactory : NotificationServiceFactory
{
    public override IMessageSender CreateSender()
    {
        return new EmailSender();
    }
}


public class SmsNotificationFactory : NotificationServiceFactory
{
    public override IMessageSender CreateSender()
    {
        return new SmsSender();
    }
}