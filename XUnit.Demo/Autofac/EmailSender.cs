using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XUnit.Demo.Autofac
{
    public class EmailSender : IEmailSender
    {
        public void Send(string email)
        {
            Console.WriteLine($"Email sent to {email}");
        }
    }

}
