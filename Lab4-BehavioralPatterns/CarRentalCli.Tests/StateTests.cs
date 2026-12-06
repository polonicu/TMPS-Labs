using CarRentalCli.Domain;
using CarRentalCli.Patterns;

namespace CarRentalCli.Tests;

public class StateTests
{
    private static Car NewCar() => new("C1", "Toyota", "Corolla", 40m);

    [Fact]
    public void A_new_vehicle_starts_available()
    {
        var car = NewCar();

        Assert.IsType<AvailableState>(car.State);
        Assert.True(car.IsAvailable);
    }

    [Fact]
    public void Valid_transitions_walk_through_all_three_states()
    {
        var car = NewCar();

        car.Rent();
        Assert.IsType<RentedState>(car.State);
        Assert.False(car.IsAvailable);

        car.Return();
        Assert.IsType<AvailableState>(car.State);

        car.SendToMaintenance();
        Assert.IsType<MaintenanceState>(car.State);
        Assert.False(car.IsAvailable);

        car.FinishMaintenance();
        Assert.IsType<AvailableState>(car.State);
    }

    [Fact]
    public void A_rented_vehicle_cannot_be_rented_again_or_sent_to_maintenance()
    {
        var car = NewCar();
        car.Rent();

        Assert.Throws<InvalidOperationException>(() => car.Rent());
        Assert.Throws<InvalidOperationException>(() => car.SendToMaintenance());
        Assert.IsType<RentedState>(car.State);
    }

    [Fact]
    public void A_vehicle_in_maintenance_cannot_be_rented_or_returned()
    {
        var car = NewCar();
        car.SendToMaintenance();

        var ex = Assert.Throws<InvalidOperationException>(() => car.Rent());
        Assert.Contains("state Maintenance", ex.Message);
        Assert.Throws<InvalidOperationException>(() => car.Return());
        Assert.IsType<MaintenanceState>(car.State);
    }

    [Fact]
    public void An_available_vehicle_cannot_be_returned_or_finish_maintenance()
    {
        var car = NewCar();

        Assert.Throws<InvalidOperationException>(() => car.Return());
        Assert.Throws<InvalidOperationException>(() => car.FinishMaintenance());
    }
}
