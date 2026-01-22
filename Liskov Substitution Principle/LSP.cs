namespace LSP;
interface INotification
{
    bool SendMessage(string message); 
    // now interface tells that it will give success and failure message

}


class EmailNotification : INotification
{
    public bool SendMessage(string message)
    {
        Console.WriteLine("Email: "+message);
        return true;
    }
}


class SMSNotification: INotification
{
    public bool SendMessage(string message)
    {
        Console.WriteLine("Email: "+message);
        return true;
    }
}

// all implementation follow same rules
// and notification can replace another 



class NotificationService
{
    public void SendMessage(INotification notif,string message)
    {
        bool response=notif.SendMessage(message);
        if (response == true)
        {
            Console.WriteLine("Message Send Successfully!");
        }
        else
        {
            Console.WriteLine("Some Error Occurred!!");
        }

    }
}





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