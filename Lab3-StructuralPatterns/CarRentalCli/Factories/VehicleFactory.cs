using CarRentalCli.Models;

namespace CarRentalCli.Factories;

/// <summary>
/// FACTORY METHOD
/// Defines the creation step as an abstract method. Each subclass decides
/// which concrete Vehicle to create. Callers only depend on VehicleFactory.
/// </summary>
public abstract class VehicleFactory
{
    public abstract Vehicle CreateVehicle(string id, string make, string model, decimal dailyRate);
}
