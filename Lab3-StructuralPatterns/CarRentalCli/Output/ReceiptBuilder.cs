using CarRentalCli.Config;
using CarRentalCli.Models;
using CarRentalCli.Pricing;

namespace CarRentalCli.Output;

/// <summary>
/// BUILDER
/// Assembles a Receipt step by step. Each step returns the builder,
/// so the steps can be chained, and Build() checks that the receipt is complete.
/// </summary>
public class ReceiptBuilder
{
    private readonly CompanyConfig _config;
    private Vehicle? _vehicle;
    private int _days;
    private IPriceQuote? _quote;

    public ReceiptBuilder()
    {
        // Uses the Singleton for company name and currency.
        _config = CompanyConfig.Instance;
    }

    public ReceiptBuilder ForVehicle(Vehicle vehicle)
    {
        _vehicle = vehicle;
        return this;
    }

    public ReceiptBuilder ForDays(int days)
    {
        _days = days;
        return this;
    }

    public ReceiptBuilder WithQuote(IPriceQuote quote)
    {
        _quote = quote;
        return this;
    }

    public Receipt Build()
    {
        if (_vehicle is null)
            throw new InvalidOperationException("A receipt needs a vehicle.");

        if (_days < 1)
            throw new InvalidOperationException("A receipt needs at least one day.");

        if (_quote is null)
            throw new InvalidOperationException("A receipt needs a price quote.");

        return new Receipt(
            _config.Name,
            $"{_vehicle.Make} {_vehicle.Model} ({_vehicle.Id})",
            _vehicle.Category,
            _days,
            _quote.Total,
            _config.Currency,
            _quote.Lines);
    }
}
