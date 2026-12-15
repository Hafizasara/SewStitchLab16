using System;
using System.Collections.Generic;
using System.Text;

namespace SewSichLa16
{
    internal class SmsSender:IMessageSender
    {
        public void SendMessage(string message)
        {
            Console.WriteLine($"Sending SMS with message: {message}");
        }
    }
}


