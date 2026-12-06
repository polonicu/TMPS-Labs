using CarRentalCli.Domain;

namespace CarRentalCli.Patterns;

/// <summary>
/// STATE: State interface.
/// Every action a vehicle can be asked to do. The Vehicle (context) forwards each call
/// to its current state object, and the state decides what happens.
/// </summary>
public interface IVehicleState
{
    string Name { get; }
    bool IsAvailable { get; }

    void Rent(Vehicle vehicle);
    void Return(Vehicle vehicle);
    void SendToMaintenance(Vehicle vehicle);
    void FinishMaintenance(Vehicle vehicle);
}

/// <summary>
/// Base for the concrete states. By default every action is forbidden, so each concrete
/// state only overrides the actions that are valid in it. This is the only place that
/// builds the "forbidden transition" message.
/// </summary>
public abstract class VehicleState : IVehicleState
{
    public abstract string Name { get; }
    public virtual bool IsAvailable => false;

    public virtual void Rent(Vehicle vehicle) => Forbidden(vehicle, "be rented");
    public virtual void Return(Vehicle vehicle) => Forbidden(vehicle, "be returned");
    public virtual void SendToMaintenance(Vehicle vehicle) => Forbidden(vehicle, "go to maintenance");
    public virtual void FinishMaintenance(Vehicle vehicle) => Forbidden(vehicle, "leave maintenance");

    private void Forbidden(Vehicle vehicle, string action) =>
        throw new InvalidOperationException($"Vehicle {vehicle.Id} cannot {action} while it is in state {Name}.");
}

/// <summary>STATE: Concrete State. Available -> Rented, or Available -> Maintenance.</summary>
public class AvailableState : VehicleState
{
    public override string Name => "Available";
    public override bool IsAvailable => true;

    public override void Rent(Vehicle vehicle) => vehicle.TransitionTo(new RentedState());
    public override void SendToMaintenance(Vehicle vehicle) => vehicle.TransitionTo(new MaintenanceState());
}

/// <summary>STATE: Concrete State. Rented -> Available. Nothing else is allowed while rented.</summary>
public class RentedState : VehicleState
{
    public override string Name => "Rented";

    public override void Return(Vehicle vehicle) => vehicle.TransitionTo(new AvailableState());
}

/// <summary>STATE: Concrete State. Maintenance -> Available. It cannot be rented until it is back.</summary>
public class MaintenanceState : VehicleState
{
    public override string Name => "Maintenance";

    public override void FinishMaintenance(Vehicle vehicle) => vehicle.TransitionTo(new AvailableState());
}
