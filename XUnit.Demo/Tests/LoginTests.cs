using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XUnit.Demo.Fixtures;

namespace XUnit.Demo.Tests
{
    public class LoginTests : IClassFixture<DriverFixture>, IDisposable
    {
        public LoginTests(DriverFixture fixture)
        {
            Console.WriteLine("xUnit: Setup before test");
        }

        [Fact]
        public void Test_1()
        {
            Console.WriteLine("xUnit: Test 1");
        }

        [Fact]
        public void Test_2()
        {
            Console.WriteLine("xUnit: Test 2");
        }

        public void Dispose()
        {
            Console.WriteLine("xUnit: Teardown after test");
        }
    }

}
