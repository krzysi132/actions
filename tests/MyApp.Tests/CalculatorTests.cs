using MyApp;

namespace MyApp.Tests;

public class CalculatorTests
{
    [Fact]
    public void Add_TwoPositiveNumbers_ReturnsSum()
    {
        Assert.Equal(6, Calculator.Add(2, 3));
    }

    [Fact]
    public void Add_NegativeNumbers_ReturnsNegativeSum()
    {
        Assert.Equal(-5, Calculator.Add(-2, -3));
    }

    [Fact]
    public void Add_Zero_ReturnsSameNumber()
    {
        Assert.Equal(7, Calculator.Add(7, 0));
    }
}
