using CarRentalCli.Domain;
using CarRentalCli.Patterns;

namespace CarRentalCli.Tests;

public class InteractionBehavioralTests
{
    private class NoReceipts : IReceiptWriter
    {
        public void Write(Vehicle vehicle, int days, IPriceQuote quote) { }
    }

    private class NoLog : IRentalLog
    {
        public void Record(Vehicle vehicle, int days, decimal total) { }
    }

    private static (CommandInvoker Invoker, IRentalService Proxy, Session Session, Car Car, StringWriter Audit) Build()
    {
        var car = new Car("C1", "Toyota", "Corolla", 40m);
        var service = new RentalService(new InMemoryVehicleRepository([car]), new NoReceipts(), new ExtrasCatalog(), new NoLog());
        var session = new Session("guest", Role.Customer);
        var audit = new StringWriter();
        car.Subscribe(new AuditLogObserver(audit));
        return (new CommandInvoker(), new AuthorizingRentalProxy(service, session), session, car, audit);
    }

    [Fact]
    public void A_command_changes_the_state_and_the_change_is_announced_to_observers()
    {
        var (invoker, proxy, _, car, audit) = Build();

        invoker.Run(new RentCommand(proxy, "C1", 2, ["gps"]));

        Assert.IsType<CarRentalCli.Patterns.RentedState>(car.State);
        Assert.Contains("C1 Toyota Corolla: Available -> Rented", audit.ToString());
    }

    [Fact]
    public void Undoing_a_command_is_also_announced_to_observers()
    {
        var (invoker, proxy, _, _, audit) = Build();
        invoker.Run(new RentCommand(proxy, "C1", 1, []));

        invoker.UndoLast();

        Assert.Contains("Rented -> Available", audit.ToString());
    }

    [Fact]
    public void A_command_blocked_by_the_proxy_changes_no_state_and_notifies_nobody()
    {
        var (invoker, proxy, _, car, audit) = Build();

        Assert.Throws<UnauthorizedAccessException>(() => invoker.Run(new SendToMaintenanceCommand(proxy, "C1")));

        Assert.True(car.IsAvailable);
        Assert.Equal("", audit.ToString());
        Assert.Empty(invoker.History);
    }
}
