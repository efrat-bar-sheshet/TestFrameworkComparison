using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;



namespace XUnit.Demo.DriverInjection
{

    namespace XUnitDriverDemo.Tests
    {
        public class GoogleTests
        {
            [Theory]
            [DriverData] 
            public void GoogleHomePageTitle(DisposableDriver disposable)
            {
                disposable.Driver.Navigate().GoToUrl("https://www.google.com");
                Assert.Contains("Google", disposable.Driver.Title);
            }

            [Theory]
            [DriverData]
            public void GoogleSearchBox(DisposableDriver disposable)
            {
                disposable.Driver.Navigate().GoToUrl("https://www.google.com");
                var searchBox = disposable.Driver.FindElement(By.Name("q"));
                Assert.NotNull(searchBox);
            }
        }
    }

}
