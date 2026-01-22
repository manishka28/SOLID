namespace OCP;
interface INotification
{
    void SendMessage(string message);
}

class EmailNotification: INotification
{
    public void SendMessage(string message)
    {
        Console.WriteLine("Email: "+message);
    }
}

class SMSNotification: INotification
{
    public void SendMessage(string message)
    {
        Console.WriteLine("SMS: "+message);
    }
}

class NotificationService
{
    public void SendMessage(INotification notif,string message)
    {
        notif.SendMessage(message);
    }
}

//now we can simply add Push Notification without making change in NotificationService
// but what if The EmailNotif sends error?? Server crashes!! (throw new Exception("Email Down"))
// But does INotification tells that it throws error. IT only tells that message will be send
// False promises -> LSP violation
// Therefore EmailService is not working well with substitute of INotification



public class RunProgram
{
    public static void Main()
    {
        INotification EmailNotif=new EmailNotification();
        INotification SMSNotif = new SMSNotification();
        NotificationService notif=new NotificationService();

        notif.SendMessage(EmailNotif,"Hello Email!");
        notif.SendMessage(SMSNotif,"Hello SMS");
        

       
    }
}