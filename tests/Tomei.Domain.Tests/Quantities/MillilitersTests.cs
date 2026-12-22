using Tomei.Domain.Quantities;

namespace Tomei.Domain.Tests.Quantities;

public class MillilitersTests
{
    // Attributes cannot hold decimal values, so [InlineData(-1m)] does not compile.
    // TheoryData<decimal> feeds the theory through [MemberData] instead.
    public static TheoryData<decimal> NegativeValues => [-0.01m, -1m, -2.5m];
    public static TheoryData<decimal> PositiveValues => [0.01m, 1m, 2.5m];

    [Theory]
    [MemberData(nameof(NegativeValues))]
    public void Constructor_with_negative_value_throws(decimal value)
    {
        var exception = Assert.Throws<DomainException>(() => new Milliliters(value));

        Assert.Contains("negativa", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(PositiveValues))]
    public void Constructor_with_positive_value_keeps_value(decimal value)
    {
        var milliliters = new Milliliters(value);

        Assert.Equal(value, milliliters.Value);
    }

    [Fact]
    public void Constructor_with_zero_is_allowed()
    {
        var milliliters = new Milliliters(0m);

        Assert.Equal(0m, milliliters.Value);
    }

    [Fact]
    public void Values_with_different_scale_are_equal()
    {
        Assert.Equal(new Milliliters(5m), new Milliliters(5.00m));
    }

    [Fact]
    public void Comparison_operators_compare_by_value()
    {
        var smaller = new Milliliters(2.5m);
        var larger = new Milliliters(5m);

        Assert.True(smaller < larger);
        Assert.True(larger > smaller);
        Assert.True(smaller <= new Milliliters(2.5m));
        Assert.False(larger <= smaller);
    }

    [Fact]
    public void Addition_returns_the_sum()
    {
        var first = new Milliliters(2.5m);
        var second = new Milliliters(5m);

        Assert.Equal(new Milliliters(7.5m), first + second);
    }

    [Fact]
    public void Subtraction_returns_the_difference()
    {
        var total = new Milliliters(5m);
        var used = new Milliliters(2m);

        Assert.Equal(new Milliliters(3m), total - used);
    }

    [Fact]
    public void Subtraction_greater_than_available_throws()
    {
        var available = new Milliliters(2.5m);
        var dose = new Milliliters(5m);

        var exception = Assert.Throws<DomainException>(() => available - dose);

        Assert.Contains("Não é possível", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ToString_shows_value_with_unit()
    {
        Assert.Equal("2.5 mL", new Milliliters(2.5m).ToString());
    }
}
