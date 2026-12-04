using System.Globalization;
using CarRentalCli.Abstractions;
using CarRentalCli.Data;
using CarRentalCli.Factories;
using CarRentalCli.Logging;
using CarRentalCli.Models;
using CarRentalCli.Pricing;
using CarRentalCli.Security;
using CarRentalCli.Services;
using CsvHelper;

namespace CarRentalCli.Tests;

public class InteractionTests
{
    private class SilentReceiptWriter : IReceiptWriter
    {
        public IPriceQuote? Last { get; private set; }
        public void Write(Vehicle vehicle, int days, IPriceQuote quote) => Last = quote;
    }

    private static (IRentalService Proxy, Session Session, SilentReceiptWriter Receipts, StringWriter Csv, Vehicle Truck) Build()
    {
        Vehicle truck = new TruckFactory(25m).CreateVehicle("T1", "Ford", "Transit", 90m);
        var csv = new StringWriter();
        var receipts = new SilentReceiptWriter();
        var service = new RentalService(
            new InMemoryVehicleRepository([truck]),
            receipts,
            new ExtrasCatalog(),
            new CsvRentalLogAdapter(new CsvWriter(csv, CultureInfo.InvariantCulture)));
        var session = new Session("guest", Role.Customer);
        return (new AuthorizingRentalProxy(service, session), session, receipts, csv, truck);
    }

    [Fact]
    public void One_rent_call_goes_through_proxy_decorators_receipt_and_csv_adapter()
    {
        var (proxy, _, receipts, csv, _) = Build();

        decimal total = proxy.Rent("T1", 2, ["ins"]);

        Assert.Equal(221m, total);
        Assert.Equal(221m, receipts.Last!.Total);
        Assert.Contains(",T1,Truck,2,221", csv.ToString());
    }

    [Fact]
    public void A_blocked_return_changes_nothing_and_a_clerk_can_then_return()
    {
        var (proxy, session, _, _, truck) = Build();
        proxy.Rent("T1", 1);

        Assert.Throws<UnauthorizedAccessException>(() => proxy.Return("T1"));
        Assert.False(truck.IsAvailable);

        session.SignInAs("clerk", Role.Clerk);
        proxy.Return("T1");
        Assert.True(truck.IsAvailable);
    }
}
