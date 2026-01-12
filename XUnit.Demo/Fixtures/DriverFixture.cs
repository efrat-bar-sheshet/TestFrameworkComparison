using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XUnit.Demo.Fixtures
{
    public class DriverFixture : IDisposable
    {
        public DriverFixture()
        {
            // One-time setup (לפני כל המחלקה)
            Console.WriteLine("xUnit: One-time setup (Driver start)");
        }

        public void Dispose()
        {
            // One-time teardown (אחרי כל המחלקה)
            Console.WriteLine("xUnit: One-time teardown (Driver stop)");
        }
    }
}
