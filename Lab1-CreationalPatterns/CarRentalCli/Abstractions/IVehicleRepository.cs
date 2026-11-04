using CarRentalCli.Models;

namespace CarRentalCli.Abstractions;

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
