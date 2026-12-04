using System.Globalization;
using CarRentalCli.Abstractions;
using CarRentalCli.Logging;
using CarRentalCli.Models;
using CsvHelper;

namespace CarRentalCli.Tests.Logging;

public class AdapterTests
{
    private static (IRentalLog Log, StringWriter Sink) Create()
    {
        var sink = new StringWriter();
        var csv = new CsvWriter(sink, CultureInfo.InvariantCulture);
        return (new CsvRentalLogAdapter(csv), sink);
    }

    private static string[] Lines(StringWriter sink) =>
        sink.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    [Fact]
    public void Adapter_writes_the_header_when_it_is_created()
    {
        var (_, sink) = Create();

        Assert.Equal("Date,VehicleId,Category,Days,Total", Lines(sink)[0]);
    }

    [Fact]
    public void Record_translates_our_call_into_one_csv_row()
    {
        var (log, sink) = Create();

        log.Record(new Truck("T1", "Ford", "Transit", 90m, 25m), 2, 205m);

        string row = Lines(sink)[1];
        Assert.EndsWith(",T1,Truck,2,205", row);
    }

    [Fact]
    public void Every_record_adds_exactly_one_row()
    {
        var (log, sink) = Create();
        var car = new Car("C1", "Toyota", "Corolla", 40m);

        log.Record(car, 1, 40m);
        log.Record(car, 2, 80m);

        Assert.Equal(3, Lines(sink).Length);
    }
}
