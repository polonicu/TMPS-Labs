namespace CarRentalCli.Domain;

/// <summary>
/// FACTORY METHOD
/// Defines the creation step as an abstract method. Each subclass decides
/// which concrete Vehicle to create. Callers only depend on VehicleFactory.
/// </summary>
public abstract class VehicleFactory
{
    public abstract Vehicle CreateVehicle(string id, string make, string model, decimal dailyRate);
}

/// <summary>
/// Factory Method implementation that creates cars.
/// </summary>
public class CarFactory : VehicleFactory
{
    public override Vehicle CreateVehicle(string id, string make, string model, decimal dailyRate) =>
        new Car(id, make, model, dailyRate);
}

/// <summary>
/// Factory Method implementation that creates trucks with a given insurance fee.
/// </summary>
public class TruckFactory : VehicleFactory
{
    private readonly decimal _insuranceFee;

    public TruckFactory(decimal insuranceFee)
    {
        _insuranceFee = insuranceFee;
    }

    public override Vehicle CreateVehicle(string id, string make, string model, decimal dailyRate) =>
        new Truck(id, make, model, dailyRate, _insuranceFee);
}
