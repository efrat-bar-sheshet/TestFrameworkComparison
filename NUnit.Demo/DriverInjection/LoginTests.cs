using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;


namespace NUnit.Demo.DriverInjection
{

    [WebDriver]
    public class LoginTests : BaseTest
    {
        [Test]
        public void Open_Google()
        {
            Driver.Navigate().GoToUrl("https://www.google.com");
            Assert.That(Driver.Title, Does.Contain("Google"));
        }
    }

}
