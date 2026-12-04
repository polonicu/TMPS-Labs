using CarRentalCli.Abstractions;
using CarRentalCli.Models;
using CarRentalCli.Pricing;

namespace CarRentalCli.Services;

/// <summary>
/// Business logic for renting and returning vehicles.
/// Depends only on abstractions (IVehicleRepository, IReceiptWriter, IRentalLog), not on concrete classes.
/// </summary>
public class RentalService : IRentalService
{
    private readonly IVehicleRepository _repository;
    private readonly IReceiptWriter _receiptWriter;
    private readonly ExtrasCatalog _extras;
    private readonly IRentalLog _log;

    public RentalService(IVehicleRepository repository, IReceiptWriter receiptWriter, ExtrasCatalog extras, IRentalLog log)
    {
        _repository = repository;
        _receiptWriter = receiptWriter;
        _extras = extras;
        _log = log;
    }

    public IReadOnlyList<Vehicle> GetAvailableVehicles() =>
        _repository.GetAll().Where(v => v.IsAvailable).ToList();

    public decimal Rent(string vehicleId, int days, IReadOnlyCollection<string>? extras = null)
    {
        var vehicle = _repository.FindById(vehicleId)
            ?? throw new KeyNotFoundException($"No vehicle with ID '{vehicleId}'.");

        if (!vehicle.IsAvailable)
            throw new InvalidOperationException($"Vehicle {vehicleId} is already rented.");

        // Quote first: if the days or an extra are invalid, nothing is changed.
        IPriceQuote quote = _extras.Quote(vehicle, days, extras);

        vehicle.IsAvailable = false;
        _repository.Update(vehicle);
        _receiptWriter.Write(vehicle, days, quote);
        _log.Record(vehicle, days, quote.Total);

        return quote.Total;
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
