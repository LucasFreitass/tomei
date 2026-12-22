using System.Globalization;

namespace Tomei.Domain.Quantities;

/// <summary>
/// Amount of active ingredient, in milligrams. Never negative.
/// Converting to millilitres depends on the vial concentration, so it lives in the dose rules, not here.
/// </summary>
public readonly record struct Milligrams : IComparable<Milligrams>
{
    // A regular constructor, not a positional record: positional parameters become public
    // init properties, and 'with' could then set an unvalidated value.
    public Milligrams(decimal value)
    {
        if (value < 0)
        {
            throw new DomainException($"A quantidade não pode ser negativa: {Format(value)}.");
        }

        Value = value;
    }

    // Get-only (no init) so that a 'with' expression cannot bypass the check above.
    public decimal Value { get; }

    public static Milligrams operator +(Milligrams left, Milligrams right) =>
        new(left.Value + right.Value);

    public static Milligrams operator -(Milligrams left, Milligrams right) =>
        left.Value >= right.Value
            ? new(left.Value - right.Value)
            : throw new DomainException(
                $"Não é possível tirar {right} de {left}: o resultado ficaria negativo.");

    public int CompareTo(Milligrams other) => Value.CompareTo(other.Value);

    public static bool operator <(Milligrams left, Milligrams right) => left.CompareTo(right) < 0;
    public static bool operator >(Milligrams left, Milligrams right) => left.CompareTo(right) > 0;
    public static bool operator <=(Milligrams left, Milligrams right) => left.CompareTo(right) <= 0;
    public static bool operator >=(Milligrams left, Milligrams right) => left.CompareTo(right) >= 0;

    // Invariant culture: this is for logs and debugging; the UI formats numbers in Portuguese.
    public override string ToString() => Format(Value);

    private static string Format(decimal amount) =>
        $"{amount.ToString(CultureInfo.InvariantCulture)} mg";
}
