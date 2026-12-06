using CarRentalCli.Patterns;

namespace CarRentalCli.Domain;

/// <summary>
/// Storage abstraction. Services depend on this interface, not on a specific storage method.
/// Future labs can add a file-based or database-based implementation without changing RentalService.
/// </summary>
public interface IVehicleRepository
{
    IReadOnlyList<Vehicle> GetAll();
    Vehicle? FindById(string id);
    void Update(Vehicle vehicle);
}

/// <summary>
/// Output abstraction. RentalService only knows that a receipt can be written,
/// not whether it goes to the console, a file, or an email.
/// </summary>
public interface IReceiptWriter
{
    void Write(Vehicle vehicle, int days, IPriceQuote quote);
}

/// <summary>
/// PROXY: Subject.
/// The interface shared by the real RentalService and its access-control proxy.
/// The menu depends on this interface and cannot tell which one it is talking to.
/// </summary>
public interface IRentalService
{
    IReadOnlyList<Vehicle> GetFleet();
    decimal Rent(string vehicleId, int days, IReadOnlyCollection<string>? extras = null);
    void Return(string vehicleId);
    void CancelRental(string vehicleId);
    void Reinstate(string vehicleId);
    void SendToMaintenance(string vehicleId);
    void FinishMaintenance(string vehicleId);
}

/// <summary>
/// ADAPTER: Target.
/// The interface our application wants for keeping a record of finished rentals.
/// </summary>
public interface IRentalLog
{
    void Record(Vehicle vehicle, int days, decimal total);
}
