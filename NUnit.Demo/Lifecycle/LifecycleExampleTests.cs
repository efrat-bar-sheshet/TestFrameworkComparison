using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;


namespace NUnit.Demo.Lifecycle
{


    [TestFixture]
    public class LifecycleExampleTests
    {
        [OneTimeSetUp]
        public void BeforeAllTests()
        {
            Console.WriteLine("Runs once before all tests in the class.");
        }

        [SetUp]
        public void BeforeEachTest()
        {
            Console.WriteLine("Runs before each test.");
        }

        [Test]
        public void Test1(string Email)
        {
            Console.WriteLine("Running Test1");
            Assert.Pass();
        }

        [Test]
        public void Test2()
        {
            Console.WriteLine("Running Test2");
            Assert.Pass();
        }

        [TearDown]
        public void AfterEachTest()
        {
            Console.WriteLine("Runs after each test.");
        }

        [OneTimeTearDown]
        public void AfterAllTests()
        {
            Console.WriteLine("Runs once after all tests in the class.");
        }


    }


}
