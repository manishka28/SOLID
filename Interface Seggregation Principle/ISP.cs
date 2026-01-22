namespace ISP;
interface INotification
{
    bool SendMessage(string message);
}
interface IScheduler
{
    void ScheduleSendAt(DateTime time);
}
class EmailNotification : INotification, IScheduler
{
    public bool SendMessage(string message)
    {
        Console.WriteLine("Email: "+message);
        return true;
    }
    public void ScheduleSendAt(DateTime time)
    {
        Console.WriteLine($"Schedule Time: {time}");
    }
}


class SMSNotification: INotification
{
    public bool SendMessage(string message)
    {
        Console.WriteLine("Email: "+message);
        return true;
    }

    // now sms needs not to implement scheduleSend.
    // we have seggregated the interfaces. 
    
}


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
    public void ScheduleSendAt(INotification notif, DateTime time)
    {
        if(notif is EmailNotification email) // violates the DIP
        {
            email.ScheduleSendAt(time);
        }
        else
        {
            Console.WriteLine("Doesn't support Scheduler! ");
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

        notif.ScheduleSendAt(EmailNotif,DateTime.Now);
        notif.ScheduleSendAt(SMSNotif,DateTime.Now);
        

       
    }
}
// notification service is high level -> it represents business logic. 


// EmailNotification and SMSNotification are low level -> they contain technical detail

// THIS violates DIP because high level modules -> low level modules



