using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using Xunit;
using Xunit.Abstractions;

namespace XUnit.Demo.Lifecycle
{


        public class LifecycleTests : IClassFixture<ClassFixtureExample>, IDisposable
        {
            private readonly ClassFixtureExample _fixture;
            private readonly ITestOutputHelper _output;

            // Constructor – רץ לפני כל טסט
            public LifecycleTests(ClassFixtureExample fixture, ITestOutputHelper output)
            {
                _fixture = fixture;
                _output = output;
                _output.WriteLine("BeforeEach -> Runs before each test (constructor)");
            }

            [Fact]
            public void Test1()
            {
                _output.WriteLine("Test1 running");
                Assert.True(true);
            }

            [Fact]
            public void Test2()
            {
                _output.WriteLine("Test2 running");
                Assert.True(true);
            }

            // Dispose – רץ אחרי כל טסט
            public void Dispose()
            {
                _output.WriteLine("AfterEach -> Runs after each test (Dispose)");
            }
        }
    }


