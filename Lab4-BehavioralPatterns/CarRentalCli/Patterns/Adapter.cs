using CarRentalCli.Domain;
using CsvHelper;

namespace CarRentalCli.Patterns;

/// <summary>One line of the CSV ledger. CsvHelper turns the public properties into columns.</summary>
public class LogRow
{
    public string Date { get; init; } = "";
    public string VehicleId { get; init; } = "";
    public string Category { get; init; } = "";
    public int Days { get; init; }
    public decimal Total { get; init; }
}

/// <summary>
/// ADAPTER (object adapter).
/// Adaptee: CsvHelper's CsvWriter, a third-party library we cannot change. Its API is
/// WriteHeader / WriteRecord / NextRecord / Flush, which does not match IRentalLog.Record.
/// The adapter translates one call into the sequence of CsvWriter calls and turns our
/// Vehicle/days/total into a LogRow the library understands.
/// </summary>
public class CsvRentalLogAdapter : IRentalLog
{
    private readonly CsvWriter _writer;

    public CsvRentalLogAdapter(CsvWriter writer)
    {
        _writer = writer;
        _writer.WriteHeader<LogRow>();
        _writer.NextRecord();
    }

    public void Record(Vehicle vehicle, int days, decimal total)
    {
        _writer.WriteRecord(new LogRow
        {
            Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            VehicleId = vehicle.Id,
            Category = vehicle.Category,
            Days = days,
            Total = total
        });
        _writer.NextRecord();
        _writer.Flush();
    }
}
