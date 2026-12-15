using System;
using System.Collections.Generic;
using System.Text;

namespace SewSichLa16
{
    internal class EmailSender : IMessageSender
    {
        public void SendMessage(string message)
        {
            Console.WriteLine($"Sending email with message: {message}");
        }
    }
}

