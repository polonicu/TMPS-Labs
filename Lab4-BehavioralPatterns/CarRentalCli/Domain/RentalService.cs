using CarRentalCli.Patterns;

namespace CarRentalCli.Domain;

/// <summary>
/// Business logic for renting, returning and servicing vehicles. The rules about which change is
/// allowed live in the vehicle's state classes, not here.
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

    public IReadOnlyList<Vehicle> GetFleet() => _repository.GetAll();

    public decimal Rent(string vehicleId, int days, IReadOnlyCollection<string>? extras = null)
    {
        var vehicle = _repository.FindById(vehicleId)
            ?? throw new KeyNotFoundException($"No vehicle with ID '{vehicleId}'.");

        // Quote first: if the days or an extra are invalid, nothing is changed.
        IPriceQuote quote = _extras.Quote(vehicle, days, extras);

        vehicle.Rent();
        _repository.Update(vehicle);
        _receiptWriter.Write(vehicle, days, quote);
        _log.Record(vehicle, days, quote.Total);

        return quote.Total;
    }

    public void Return(string vehicleId) => Change(vehicleId, v => v.Return());

    public void CancelRental(string vehicleId) => Change(vehicleId, v => v.Return());

    public void Reinstate(string vehicleId) => Change(vehicleId, v => v.Rent());

    public void SendToMaintenance(string vehicleId) => Change(vehicleId, v => v.SendToMaintenance());

    public void FinishMaintenance(string vehicleId) => Change(vehicleId, v => v.FinishMaintenance());

    private void Change(string vehicleId, Action<Vehicle> transition)
    {
        var vehicle = _repository.FindById(vehicleId)
            ?? throw new KeyNotFoundException($"No vehicle with ID '{vehicleId}'.");

        transition(vehicle);
        _repository.Update(vehicle);
    }
}
