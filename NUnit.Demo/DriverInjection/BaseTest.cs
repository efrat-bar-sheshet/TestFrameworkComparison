using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using OpenQA.Selenium;


namespace NUnit.Demo.DriverInjection
{

    public abstract class BaseTest
    {
        protected IWebDriver Driver =>
            TestContext.CurrentContext.Test.Properties.Get("Driver") as IWebDriver;
    }

}
