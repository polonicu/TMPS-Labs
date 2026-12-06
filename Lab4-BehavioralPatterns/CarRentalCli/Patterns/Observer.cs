using CarRentalCli.Domain;

namespace CarRentalCli.Patterns;

/// <summary>
/// OBSERVER: Observer interface.
/// The vehicle only knows this interface, never the concrete observers.
/// </summary>
public interface IVehicleObserver
{
    void OnStateChanged(Vehicle vehicle, string from, string to);
}

/// <summary>OBSERVER: Subject interface. Observers can join and leave while the program runs.</summary>
public interface IVehicleSubject
{
    void Subscribe(IVehicleObserver observer);
    void Unsubscribe(IVehicleObserver observer);
}

/// <summary>OBSERVER: Concrete Observer. Writes one audit line for every state change.</summary>
public class AuditLogObserver : IVehicleObserver
{
    private readonly TextWriter _output;

    public AuditLogObserver(TextWriter output)
    {
        _output = output;
    }

    public void OnStateChanged(Vehicle vehicle, string from, string to) =>
        _output.WriteLine($"  [audit] {vehicle.Id} {vehicle.Make} {vehicle.Model}: {from} -> {to}");
}

/// <summary>OBSERVER: Concrete Observer. Prints an alert when a vehicle goes to maintenance.</summary>
public class MaintenanceAlertObserver : IVehicleObserver
{
    private readonly TextWriter _output;

    public MaintenanceAlertObserver(TextWriter output)
    {
        _output = output;
    }

    public void OnStateChanged(Vehicle vehicle, string from, string to)
    {
        if (to == "Maintenance")
            _output.WriteLine($"  [alert] {vehicle.Id} is out of service for maintenance.");
    }
}
