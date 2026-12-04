using System.Reflection;

namespace CarRentalCli.Pricing;

/// <summary>
/// DECORATOR: Base Decorator.
/// Wraps another IPriceQuote and implements the same interface. It forwards to the wrapped
/// quote and adds its own extra cost and receipt line. Because wrapping works at runtime,
/// any combination of extras can be stacked without a subclass per combination.
/// </summary>
public abstract class QuoteDecorator : IPriceQuote
{
    private readonly IPriceQuote _inner;

    protected QuoteDecorator(IPriceQuote inner)
    {
        _inner = inner;
    }

    public int Days => _inner.Days;

    protected abstract decimal ExtraCost { get; }

    public decimal Total => _inner.Total + ExtraCost;

    public IReadOnlyList<string> Lines =>
        [.. _inner.Lines, $"{GetType().GetCustomAttribute<QuoteExtraAttribute>()!.Label}: +{ExtraCost:F2}"];
}
