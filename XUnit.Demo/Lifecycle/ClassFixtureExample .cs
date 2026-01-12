using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XUnit.Demo.Lifecycle
{

        // Fixture שרץ פעם אחת לפני כל הקלאס ואחרי כל הקלאס
        public class ClassFixtureExample : IDisposable
        {
            public ClassFixtureExample()
            {
                Console.WriteLine("BeforeAll -> Runs once before all tests in the class");
            }

            public void Dispose()
            {
                Console.WriteLine("AfterAll -> Runs once after all tests in the class");
            }
        }
}
