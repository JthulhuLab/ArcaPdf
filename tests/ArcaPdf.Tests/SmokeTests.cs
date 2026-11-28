using System.Reflection;

namespace ArcaPdf.Tests;

public class SmokeTests
{
    [Fact]
    public void LibraryAssemblyLoads()
    {
        var assembly = Assembly.Load("ArcaPdf");

        Assert.Equal("ArcaPdf", assembly.GetName().Name);
    }
}
