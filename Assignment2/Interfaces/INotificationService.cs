using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2.Interfaces
{
    internal interface INotificationService
    {
        public string? recipient { get; set; }

        public string? message { get; set; }


        public void SendNotification(string message , string recipient);

    }
}
