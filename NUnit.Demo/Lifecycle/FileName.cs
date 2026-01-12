using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NUnit.Demo.Lifecycle
{
    [SetUpFixture]
    internal class FileName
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
    }
}
