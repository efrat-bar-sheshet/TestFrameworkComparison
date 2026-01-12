using System;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;

namespace NUnit.Demo.DriverInjection
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class WebDriverAttribute : Attribute, ITestAction
    {
        public IWebDriver Driver { get; private set; }

        public void BeforeTest(ITest test)
        {
            new DriverManager().SetUpDriver(new ChromeConfig());

            Driver = new ChromeDriver();

            test.Properties.Set("Driver", Driver);
        }

        public void AfterTest(ITest test)
        {
            Driver?.Quit();
        }

        public ActionTargets Targets => ActionTargets.Test;
    }
}
