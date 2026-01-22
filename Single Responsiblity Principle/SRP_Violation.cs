// The email service and sms service it seemed to be single responsiblity .
// But do they come under single actor? 
// Email team -> different rules (SMTP, email templates and all, etc)
// SMS team -> SMS vendor , etc. 
// So they are two different actors!! 
// Why to keep in single file???
namespace SRP_Violation;
public class NotificationService
{
    public void SendNotification(string type, string message)
    {
         if (type == "email")
    {
        Console.WriteLine($"Email send {message}");
    }
    else if (type == "sms")
    {
        Console.WriteLine($"SMS send {message}");
    }
    }


}

public class RunProgram
{
    public static void Main()
    {
        NotificationService notif=new NotificationService();

        notif.SendNotification("email"," Hello Email!");
        notif.SendNotification("sms", "Hello SMS");
    }
}
