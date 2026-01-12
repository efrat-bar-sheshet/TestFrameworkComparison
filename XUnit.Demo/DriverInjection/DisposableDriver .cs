using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace XUnit.Demo.DriverInjection
{
 

    namespace XUnitDriverDemo
    {
        public class DisposableDriver : IDisposable
        {
            public IWebDriver Driver { get; }

            public DisposableDriver()
            {
                Driver = new ChromeDriver();
                Driver.Manage().Window.Maximize();
            }

            public void Dispose()
            {
                Driver.Quit();
            }
        }
    }

}
