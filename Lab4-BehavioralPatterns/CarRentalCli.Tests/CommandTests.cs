using CarRentalCli.Domain;
using CarRentalCli.Patterns;

namespace CarRentalCli.Tests;

public class CommandTests
{
    private class NoReceipts : IReceiptWriter
    {
        public void Write(Vehicle vehicle, int days, IPriceQuote quote) { }
    }

    private class NoLog : IRentalLog
    {
        public void Record(Vehicle vehicle, int days, decimal total) { }
    }

    private static (IRentalService Service, Car Car) Build()
    {
        var car = new Car("C1", "Toyota", "Corolla", 40m);
        var service = new RentalService(new InMemoryVehicleRepository([car]), new NoReceipts(), new ExtrasCatalog(), new NoLog());
        return (service, car);
    }

    [Fact]
    public void Execute_then_undo_restores_the_original_state_for_every_command()
    {
        var (service, car) = Build();
        var invoker = new CommandInvoker();

        invoker.Run(new RentCommand(service, "C1", 2, []));
        Assert.False(car.IsAvailable);
        invoker.UndoLast();
        Assert.True(car.IsAvailable);

        invoker.Run(new SendToMaintenanceCommand(service, "C1"));
        invoker.UndoLast();
        Assert.True(car.IsAvailable);

        car.Rent();
        invoker.Run(new ReturnCommand(service, "C1"));
        Assert.True(car.IsAvailable);
        invoker.UndoLast();
        Assert.False(car.IsAvailable);
    }

    [Fact]
    public void Undo_goes_back_one_command_at_a_time_in_reverse_order()
    {
        var (service, car) = Build();
        var invoker = new CommandInvoker();
        invoker.Run(new RentCommand(service, "C1", 1, []));
        invoker.Run(new ReturnCommand(service, "C1"));
        invoker.Run(new SendToMaintenanceCommand(service, "C1"));

        Assert.Equal("Send C1 to maintenance", invoker.UndoLast());
        Assert.Equal("Return C1", invoker.UndoLast());
        Assert.False(car.IsAvailable);
        Assert.Equal("Rent C1 for 1 day(s)", invoker.UndoLast());
        Assert.True(car.IsAvailable);
    }

    [Fact]
    public void A_command_that_fails_is_not_added_to_the_history()
    {
        var (service, _) = Build();
        var invoker = new CommandInvoker();

        Assert.Throws<InvalidOperationException>(() => invoker.Run(new ReturnCommand(service, "C1")));

        Assert.Empty(invoker.History);
        Assert.Null(invoker.UndoLast());
    }

    [Fact]
    public void History_lists_the_commands_oldest_first()
    {
        var (service, _) = Build();
        var invoker = new CommandInvoker();

        invoker.Run(new RentCommand(service, "C1", 3, []));
        invoker.Run(new ReturnCommand(service, "C1"));

        Assert.Equal(["Rent C1 for 3 day(s)", "Return C1"], invoker.History);
    }

    [Fact]
    public void Commands_can_be_replaced_by_new_ones_without_touching_the_invoker()
    {
        var invoker = new CommandInvoker();
        var log = new List<string>();

        invoker.Run(new LambdaCommand("custom", () => log.Add("do"), () => log.Add("undo")));
        invoker.UndoLast();

        Assert.Equal(["do", "undo"], log);
    }

    private class LambdaCommand : IRentalCommand
    {
        private readonly Action _execute;
        private readonly Action _undo;

        public LambdaCommand(string description, Action execute, Action undo)
        {
            Description = description;
            _execute = execute;
            _undo = undo;
        }

        public string Description { get; }
        public void Execute() => _execute();
        public void Undo() => _undo();
    }
}
