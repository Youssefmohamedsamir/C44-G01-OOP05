using Assignment2.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2.Classes
{
    internal class EmailNotificationService : INotificationService
    {
        public string? recipient { get ; set ; }
        public string? message { get ; set ; }


       


        public void SendNotification(string message, string recipient)
        {
            Console.WriteLine($"Email Message is {this.message} and recipient is {this.recipient}");
        }
    }
}
