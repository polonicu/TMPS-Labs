using CarRentalCli.Abstractions;
using CarRentalCli.Models;

namespace CarRentalCli.Services;

/// <summary>
/// Business logic for renting and returning vehicles.
/// Depends only on abstractions (IVehicleRepository, IReceiptWriter), not on concrete classes.
/// </summary>
public class RentalService
{
    private readonly IVehicleRepository _repository;
    private readonly IReceiptWriter _receiptWriter;

    public RentalService(IVehicleRepository repository, IReceiptWriter receiptWriter)
    {
        _repository = repository;
        _receiptWriter = receiptWriter;
    }

    public IReadOnlyList<Vehicle> GetAvailableVehicles() =>
        _repository.GetAll().Where(v => v.IsAvailable).ToList();

    public decimal Rent(string vehicleId, int days)
    {
        var vehicle = _repository.FindById(vehicleId)
            ?? throw new KeyNotFoundException($"No vehicle with ID '{vehicleId}'.");

        if (!vehicle.IsAvailable)
            throw new InvalidOperationException($"Vehicle {vehicleId} is already rented.");

        // Calculate first: if the days are invalid, nothing is changed.
        decimal total = vehicle.CalculateRentalCost(days);

        vehicle.IsAvailable = false;
        _repository.Update(vehicle);
        _receiptWriter.Write(vehicle, days, total);

        return total;
    }

    public void Return(string vehicleId)
    {
        var vehicle = _repository.FindById(vehicleId)
            ?? throw new KeyNotFoundException($"No vehicle with ID '{vehicleId}'.");

        if (vehicle.IsAvailable)
            throw new InvalidOperationException($"Vehicle {vehicleId} is not currently rented.");

        vehicle.IsAvailable = true;
        _repository.Update(vehicle);
    }
}
