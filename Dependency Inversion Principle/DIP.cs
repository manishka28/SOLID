namespace DIP;

// NotificationService --> INotification , IScheduler <-- (EmailNotification, SMSNotification)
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

    
    
}


class NotificationService
{
    

    INotification notif;
    IScheduler scheduler;

    public NotificationService(INotification notif, IScheduler scheduler)
    {
        this.notif=notif;
        this.scheduler=scheduler;
    }

    public void SendMessage(string message)
    {
        notif.SendMessage(message);
    }
    
    public void ScheduleSendAt(DateTime time)
    {
        if (scheduler == null)
        {
            Console.WriteLine("Scheduler Service Not Active");
        }
        else
        {
            scheduler.ScheduleSendAt(time);
        }
        
    }

}

public class RunProgram
{
    public static void Main()
    {
        INotification EmailNotif=new EmailNotification();
        IScheduler emailScheduler= (IScheduler)EmailNotif;

        NotificationService emailService=new NotificationService(EmailNotif,emailScheduler);

        emailService.SendMessage("Hello Email!");

        emailService.ScheduleSendAt(DateTime.Now);


        INotification SMSNotif=new SMSNotification();
        IScheduler SMSScheduler=null;
        NotificationService SMSService=new NotificationService(SMSNotif,SMSScheduler);

        SMSService.SendMessage("Hello SMS!");
        SMSService.ScheduleSendAt(DateTime.Now);
    }
}