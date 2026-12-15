using SewSichLa16;

class Program
{
    static void Main(string[] args)
    {
        IMessageSender sender = new EmailSender(); 
        MessageService service = new MessageService(sender);
        service.Notify();
        Console.ReadLine();
    }
}


