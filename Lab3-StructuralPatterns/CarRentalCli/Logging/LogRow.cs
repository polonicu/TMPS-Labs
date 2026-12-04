namespace CarRentalCli.Logging;

/// <summary>One line of the CSV ledger. CsvHelper turns the public properties into columns.</summary>
public class LogRow
{
    public string Date { get; init; } = "";
    public string VehicleId { get; init; } = "";
    public string Category { get; init; } = "";
    public int Days { get; init; }
    public decimal Total { get; init; }
}
