using Tomei.Domain.Quantities;

namespace Tomei.Domain.Tests.Quantities;

public class SyringeUnitsTests
{
    // Attributes cannot hold decimal values, so [InlineData(-1m)] does not compile.
    // TheoryData<decimal> feeds the theory through [MemberData] instead.
    public static TheoryData<decimal> NegativeValues => [-0.01m, -1m, -2.5m];
    public static TheoryData<decimal> PositiveValues => [0.01m, 1m, 2.5m];

    [Theory]
    [MemberData(nameof(NegativeValues))]
    public void Constructor_with_negative_value_throws(decimal value)
    {
        var exception = Assert.Throws<DomainException>(() => new SyringeUnits(value));

        Assert.Contains("negativa", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(PositiveValues))]
    public void Constructor_with_positive_value_keeps_value(decimal value)
    {
        var syringeUnits = new SyringeUnits(value);

        Assert.Equal(value, syringeUnits.Value);
    }

    [Fact]
    public void Constructor_with_zero_is_allowed()
    {
        var syringeUnits = new SyringeUnits(0m);

        Assert.Equal(0m, syringeUnits.Value);
    }

    [Fact]
    public void Values_with_different_scale_are_equal()
    {
        Assert.Equal(new SyringeUnits(5m), new SyringeUnits(5.00m));
    }

    [Fact]
    public void Comparison_operators_compare_by_value()
    {
        var smaller = new SyringeUnits(2.5m);
        var larger = new SyringeUnits(5m);

        Assert.True(smaller < larger);
        Assert.True(larger > smaller);
        Assert.True(smaller <= new SyringeUnits(2.5m));
        Assert.False(larger <= smaller);
    }

    [Fact]
    public void ToString_shows_value_with_unit()
    {
        Assert.Equal("2.5 U", new SyringeUnits(2.5m).ToString());
    }
}
