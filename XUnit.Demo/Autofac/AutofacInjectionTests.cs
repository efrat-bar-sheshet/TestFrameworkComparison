using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autofac;
using Xunit;


namespace XUnit.Demo.Autofac
{
    public class AutofacInjectionTests
    {
        [Fact]
        public void Autofac_injects_dependencies_correctly()
        {
            // בניית ה-Container (מקביל ל-Spring ApplicationContext)
            var builder = new ContainerBuilder();

            builder.RegisterType<EmailSender>()
                   .As<IEmailSender>();

            builder.RegisterType<UserService>()
                   .AsSelf();

            using var container = builder.Build();

            // Autofac פותר את התלויות לבד
            var service = container.Resolve<UserService>();

            service.RegisterUser("test@example.com");
        }
    }

}
