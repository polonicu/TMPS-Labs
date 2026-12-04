using CarRentalCli.Models;

namespace CarRentalCli.Factories;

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
