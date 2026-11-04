using CarRentalCli.Models;

namespace CarRentalCli.Factories;

/// <summary>
/// Factory Method implementation that creates cars.
/// </summary>
public class CarFactory : VehicleFactory
{
    public override Vehicle CreateVehicle(string id, string make, string model, decimal dailyRate) =>
        new Car(id, make, model, dailyRate);
}
