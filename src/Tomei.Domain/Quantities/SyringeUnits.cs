using System.Globalization;

namespace Tomei.Domain.Quantities;

/// <summary>
/// Marks on a syringe scale. Never negative.
/// The volume of one unit depends on the syringe (U-100: 100 units per mL; U-40: 40 units per mL),
/// so converting to millilitres lives in the dose rules, not here.
/// </summary>
public readonly record struct SyringeUnits : IComparable<SyringeUnits>
{
    // A regular constructor, not a positional record: positional parameters become public
    // init properties, and 'with' could then set an unvalidated value.
    public SyringeUnits(decimal value)
    {
        if (value < 0)
        {
            throw new DomainException($"A quantidade não pode ser negativa: {Format(value)}.");
        }

        Value = value;
    }

    // Get-only (no init) so that a 'with' expression cannot bypass the check above.
    public decimal Value { get; }

    public int CompareTo(SyringeUnits other) => Value.CompareTo(other.Value);

    public static bool operator <(SyringeUnits left, SyringeUnits right) => left.CompareTo(right) < 0;
    public static bool operator >(SyringeUnits left, SyringeUnits right) => left.CompareTo(right) > 0;
    public static bool operator <=(SyringeUnits left, SyringeUnits right) => left.CompareTo(right) <= 0;
    public static bool operator >=(SyringeUnits left, SyringeUnits right) => left.CompareTo(right) >= 0;

    // Invariant culture: this is for logs and debugging; the UI formats numbers in Portuguese.
    public override string ToString() => Format(Value);

    private static string Format(decimal amount) =>
        $"{amount.ToString(CultureInfo.InvariantCulture)} U";
}
