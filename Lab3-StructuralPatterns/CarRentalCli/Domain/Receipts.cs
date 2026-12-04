using System.Text;
using CarRentalCli.Patterns;

namespace CarRentalCli.Domain;

/// <summary>
/// The finished product of ReceiptBuilder. It is created only through the builder,
/// so every receipt that exists is complete.
/// </summary>
public class Receipt
{
    public Receipt(string companyName, string vehicle, string category, int days, decimal total, string currency, IReadOnlyList<string> lines)
    {
        CompanyName = companyName;
        Vehicle = vehicle;
        Category = category;
        Days = days;
        Total = total;
        Currency = currency;
        Lines = lines;
    }

    public string CompanyName { get; }
    public string Vehicle { get; }
    public string Category { get; }
    public int Days { get; }
    public decimal Total { get; }
    public string Currency { get; }
    public IReadOnlyList<string> Lines { get; }

    public string Render()
    {
        const string divider = "------------------------------------------";

        var sb = new StringBuilder();
        sb.AppendLine(divider);
        sb.AppendLine($"  {CompanyName.ToUpperInvariant()} - RECEIPT");
        sb.AppendLine(divider);
        sb.AppendLine($"  Vehicle:  {Vehicle}");
        sb.AppendLine($"  Type:     {Category}");
        sb.AppendLine($"  Days:     {Days}");
        foreach (string line in Lines)
            sb.AppendLine($"    - {line}");
        sb.AppendLine($"  Total:    {Total:F2} {Currency}");
        sb.Append(divider);
        return sb.ToString();
    }
}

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

/// <summary>
/// Uses the Builder to create a receipt, then prints it to the console.
/// </summary>
public class ConsoleReceiptWriter : IReceiptWriter
{
    public void Write(Vehicle vehicle, int days, IPriceQuote quote)
    {
        Receipt receipt = new ReceiptBuilder()
            .ForVehicle(vehicle)
            .ForDays(days)
            .WithQuote(quote)
            .Build();

        Console.WriteLine();
        Console.WriteLine(receipt.Render());
    }
}
