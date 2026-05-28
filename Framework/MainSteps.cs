namespace Framework;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    [TestCase(15, 0)]
    [TestCase(5, 5)]
    [TestCase(7, 8)]
    [TestCase(14, 1)]
    public void Test1(int a, int b)
    {
        int sum = a+b;
        Assert.That(sum, Is.EqualTo(15), "The numbers won't add 15");
    }
}