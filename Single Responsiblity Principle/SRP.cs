namespace SRP;
class EmailNotification
{
    public void SendMessage(string message)
    {
        // any changes in business logic of email will be done here. 
        //Separate from SMS.
        Console.WriteLine("Email send "+message);
    }
}

class SMSNotification
{
    public void SendMessage(string message)
    {
        Console.WriteLine("SMS send "+message);
    }
}



class NotificationService
{
    // now notification service has to just send notification.
    // even if any changes come in email or sms it wont effect Notification

    // BUT OCP is still violated. 
    // Because is we add push notificatiopn then we have to "modify" this. 
    EmailNotification email=new EmailNotification();
    SMSNotification sms=new SMSNotification();

    public void SendEmail(string message)
    {
        email.SendMessage(message);
    }

    public void SendSMS(string message)
    {
        sms.SendMessage(message);
    }
    

}

// public class RunProgram
// {
//     public static void Main()
//     {
//         NotificationService notif=new NotificationService();

        
//         notif.SendEmail("Email ");
//         notif.SendSMS("SMS");
//     }
// }