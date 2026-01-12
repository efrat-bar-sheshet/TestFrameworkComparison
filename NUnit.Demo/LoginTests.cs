using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NUnit.Demo
{
    [TestFixture]
    public class LoginTests
    {
        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            Console.WriteLine("NUnit: One-time setup (Driver start)");
        }

        [SetUp]
        public void Setup()
        {
            Console.WriteLine("NUnit: Setup before test");
        }

        [Test]
        public void Test_1()
        {
            Console.WriteLine("NUnit: Test 1");
        }

        [Test]
        public void Test_2()
        {
            Console.WriteLine("NUnit: Test 2");
        }

        [TearDown]
        public void TearDown()
        {
            Console.WriteLine("NUnit: Teardown after test");
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            Console.WriteLine("NUnit: One-time teardown (Driver stop)");
        }
    }

}
