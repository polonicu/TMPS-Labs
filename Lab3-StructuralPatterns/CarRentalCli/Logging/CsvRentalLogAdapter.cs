using CarRentalCli.Abstractions;
using CarRentalCli.Models;
using CsvHelper;

namespace CarRentalCli.Logging;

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
