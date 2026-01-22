// now what if we need to schedule email; and we add the method for this in notifcation interface
namespace ISP_Violation;
interface INotification
{
    bool SendMessage(string message);
    void ScheduleSendAt(DateTime time);
}

class EmailNotification : INotification
{
    public bool SendMessage(string message)
    {
        Console.WriteLine("Email: "+message);
        return true;
    }
    public void ScheduleSendAt(DateTime time)
    {
        Console.WriteLine("Schedule Time: ",time);
    }
}


class SMSNotification: INotification
{
    public bool SendMessage(string message)
    {
        Console.WriteLine("Email: "+message);
        return true;
    }
    public void ScheduleSendAt(DateTime time)
    {
        throw new Exception("Can't Schedule!");
    }

    // but can we schedule to send message in SMS?? 
    // but SMSNotification have to implement ScheduleSendAt because it implemets INotification

}