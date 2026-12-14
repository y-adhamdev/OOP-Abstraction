interface INotification
{
    void Send(string message);
}
class EmailNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"Sending Email: {message}");
    }
}
class SmsNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"Sending SMS: {message}");
    }
}

class PushNotification : INotification
{
    public void Send(string message)
    {
        System.Console.WriteLine($"Sending push notification: {message}");
    }
}

class Program
{
    static void Main()
    {
        INotification[] notifications =
        [
            new EmailNotification(),
            new SmsNotification(),
            new PushNotification()
        ];

        foreach(INotification notification in notifications)
        {
            notification.Send("Hello!");
        }
    }
}