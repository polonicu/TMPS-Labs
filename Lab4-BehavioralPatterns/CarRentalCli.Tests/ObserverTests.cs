using CarRentalCli.Domain;
using CarRentalCli.Patterns;

namespace CarRentalCli.Tests;

public class ObserverTests
{
    private class Recorder : IVehicleObserver
    {
        public List<string> Events { get; } = [];
        public void OnStateChanged(Vehicle vehicle, string from, string to) => Events.Add($"{vehicle.Id}:{from}->{to}");
    }

    private static Car NewCar(string id = "C1") => new(id, "Toyota", "Corolla", 40m);

    [Fact]
    public void Every_subscribed_observer_is_notified_with_the_old_and_new_state()
    {
        var car = NewCar();
        var first = new Recorder();
        var second = new Recorder();
        car.Subscribe(first);
        car.Subscribe(second);

        car.Rent();

        Assert.Equal(["C1:Available->Rented"], first.Events);
        Assert.Equal(first.Events, second.Events);
    }

    [Fact]
    public void An_unsubscribed_observer_is_not_notified_but_the_others_still_are()
    {
        var car = NewCar();
        var leaving = new Recorder();
        var staying = new Recorder();
        car.Subscribe(leaving);
        car.Subscribe(staying);

        car.Unsubscribe(leaving);
        car.Rent();

        Assert.Empty(leaving.Events);
        Assert.Single(staying.Events);
    }

    [Fact]
    public void A_rejected_transition_notifies_nobody()
    {
        var car = NewCar();
        var recorder = new Recorder();
        car.Rent();
        car.Subscribe(recorder);

        Assert.Throws<InvalidOperationException>(() => car.Rent());

        Assert.Empty(recorder.Events);
    }

    [Fact]
    public void Subscribing_twice_does_not_notify_twice()
    {
        var car = NewCar();
        var recorder = new Recorder();
        car.Subscribe(recorder);
        car.Subscribe(recorder);

        car.Rent();

        Assert.Single(recorder.Events);
    }

    [Fact]
    public void Concrete_observers_write_their_own_output_for_the_state_they_care_about()
    {
        var car = NewCar();
        var audit = new StringWriter();
        var alerts = new StringWriter();
        car.Subscribe(new AuditLogObserver(audit));
        car.Subscribe(new MaintenanceAlertObserver(alerts));

        car.Rent();
        car.Return();
        car.SendToMaintenance();

        Assert.Equal(3, audit.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries).Length);
        Assert.Contains("C1 is out of service", alerts.ToString());
        Assert.Single(alerts.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries));
    }
}
