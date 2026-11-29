using Microsoft.VisualStudio.TestTools.UnitTesting;

[assembly: DoNotParallelize]

namespace AgentOperationsCockpit.Tests;

[TestClass]
public sealed class RuntimeSmokeTests
{
    [TestMethod]
    public void ProductTestsRunOnDotNet11()
    {
        Assert.AreEqual(11, Environment.Version.Major);
    }
}
