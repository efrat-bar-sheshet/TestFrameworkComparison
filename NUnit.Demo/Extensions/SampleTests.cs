using NUnit.Demo.Extensions;
using NUnit.Framework;

namespace XUnit.Demo.Extensions
{


    [TestFixture]
    public class SampleTests
    {
        [Test]
        [LogExtension]
        public void My_First_Test()
        {
            Assert.Pass();
        }
    }

}
