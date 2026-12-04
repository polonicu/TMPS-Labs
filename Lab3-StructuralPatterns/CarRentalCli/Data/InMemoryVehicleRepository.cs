using CarRentalCli.Abstractions;
using CarRentalCli.Models;

namespace CarRentalCli.Data;

/// <summary>
/// Keeps vehicles in memory. The fleet is passed in from outside (Dependency Injection),
/// so this class does not decide which vehicles exist.
/// </summary>
public class InMemoryVehicleRepository : IVehicleRepository
{
    private readonly List<Vehicle> _vehicles;

    public InMemoryVehicleRepository(IEnumerable<Vehicle> vehicles)
    {
        _vehicles = vehicles.ToList();
    }

    public IReadOnlyList<Vehicle> GetAll() => _vehicles.AsReadOnly();

    public Vehicle? FindById(string id) =>
        _vehicles.FirstOrDefault(v => v.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

    public void Update(Vehicle vehicle)
    {
        // In memory, the object is already updated by reference.
        // A database implementation would save changes here.
    }
}
