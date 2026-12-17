using ExceptionHandling;

namespace Modul11.Tests;

[TestClass]
public sealed class CalculatorTests
{
    [TestMethod]
    public void Add_Zero_Does_Not_Change_Number()
    {
        // Calculator instanzieren
        var calc = new Calculator();

        // Add mit 0 aufrufen
        var result = calc.Add(1.0, 0.0);

        // Ergebnis überprüfen
        Assert.AreEqual(1.0, result);
    }

    [TestMethod]
    public void Mult_ByZero_ReturnsZero()
    {
        // Arrange
        var calc = new Calculator();

        // Act
        var result = calc.Multiply(1.0, 0.0);

        // Assert
        Assert.AreEqual(0.0, result, "Everything multiplied by 0 must yield 0");
    }

    [TestMethod]
    public void Div_ByZero_Throws_DivideByZeroException()
    {
        // Arrange
        var calc = new Calculator();

        // Act + Assert
        Assert.Throws<DivideByZeroException>(()=>calc.Divide(1.0, 0.0));
    }

    // Für TDD = TestDrivenDevelopment : Rot-Grün-Refaktorieren
    [TestMethod]
    public void Sqr_Of4_Returns2()
    {
        // Arrange
        var calc = new Calculator();

        // Act
        var result = calc.Sqr(4.0);

        // Assert
        Assert.AreEqual(2.0, result);
    }
}
