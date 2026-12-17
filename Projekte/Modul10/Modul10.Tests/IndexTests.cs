using Mod10Web.Pages;
using Modul10.Tests.Helpers;

namespace Modul10.Tests;

[TestClass]
public sealed class IndexTests
{
    [TestMethod]
    public void OnGet_WithNoVirus_Works()
    {
        // Arrange
        var model = new IndexModel(new DummyScanService(true));

        // Act
        model.OnGet();

        // Assert
        // Wenn wir hier ankommen war kein Virus
    }

    [TestMethod]
    public void OnGet_WithVirusDetected_ThrowsException()
    {
        // Arrange
        var model = new IndexModel(new DummyScanService(false));

        // Act + Assert
        Assert.Throws<Exception>(()=>model.OnGet());
    }
}
