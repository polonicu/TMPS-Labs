using System.Reflection;
using CarRentalCli.Domain;

namespace CarRentalCli.Patterns;

/// <summary>
/// DECORATOR: Component.
/// The common interface of a plain price and of every price wrapped by extras.
/// Client code (RentalService, receipts) only ever sees this interface.
/// </summary>
public interface IPriceQuote
{
    int Days { get; }
    decimal Total { get; }
    IReadOnlyList<string> Lines { get; }
}

/// <summary>
/// DECORATOR: Concrete Component. The price of the vehicle alone, from Vehicle.CalculateRentalCost.
/// </summary>
public class BaseQuote : IPriceQuote
{
    private readonly Vehicle _vehicle;

    public BaseQuote(Vehicle vehicle, int days)
    {
        _vehicle = vehicle;
        Days = days;
        Total = vehicle.CalculateRentalCost(days);
    }

    public int Days { get; }
    public decimal Total { get; }

    public IReadOnlyList<string> Lines =>
        [$"{_vehicle.Make} {_vehicle.Model} x {Days} day(s): {Total:F2}"];
}

/// <summary>
/// Marks a decorator as a rental extra the customer can pick. ExtrasCatalog finds
/// marked classes by itself, so a new extra is a new class and nothing else.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class QuoteExtraAttribute : Attribute
{
    public QuoteExtraAttribute(string code, string label)
    {
        Code = code;
        Label = label;
    }

    public string Code { get; }
    public string Label { get; }
}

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

/// <summary>DECORATOR: Concrete Decorator. A GPS navigator, charged per day.</summary>
[QuoteExtra("gps", "GPS navigator")]
public class GpsDecorator : QuoteDecorator
{
    public GpsDecorator(IPriceQuote inner) : base(inner) { }

    protected override decimal ExtraCost => 4m * Days;
}

/// <summary>DECORATOR: Concrete Decorator. A child seat, one flat fee per rental.</summary>
[QuoteExtra("seat", "Child seat")]
public class ChildSeatDecorator : QuoteDecorator
{
    public ChildSeatDecorator(IPriceQuote inner) : base(inner) { }

    protected override decimal ExtraCost => 15m;
}

/// <summary>DECORATOR: Concrete Decorator. Full insurance, charged per day.</summary>
[QuoteExtra("ins", "Full insurance")]
public class FullInsuranceDecorator : QuoteDecorator
{
    public FullInsuranceDecorator(IPriceQuote inner) : base(inner) { }

    protected override decimal ExtraCost => 8m * Days;
}
