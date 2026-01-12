using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XUnit.Demo.Autofac
{

    public class UserService
    {
        private readonly IEmailSender _emailSender;

        // Constructor Injection – בדיוק כמו ב-Spring
        public UserService(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        public void RegisterUser(string email)
        {
            _emailSender.Send(email);
        }
    }
}
