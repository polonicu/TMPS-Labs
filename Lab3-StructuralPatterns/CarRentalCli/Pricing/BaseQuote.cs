using CarRentalCli.Models;

namespace CarRentalCli.Pricing;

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
