namespace NUnit.Demo;

public class Tests
{
    [TestFixture]
    public class SanityTests
    {
        [Test]
        public void NUnit4_IsReady()
        {
            Assert.That(1 + 1, Is.EqualTo(2));
        }
    }
}
