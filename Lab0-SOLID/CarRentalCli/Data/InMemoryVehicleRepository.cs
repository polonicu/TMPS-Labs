using CarRentalCli.Abstractions;
using CarRentalCli.Models;

namespace CarRentalCli.Data;

/// <summary>
/// Keeps vehicles in a list in memory. Data is lost when the program closes.
/// </summary>
public class InMemoryVehicleRepository : IVehicleRepository
{
    private readonly List<Vehicle> _vehicles =
    [
        new Car("C1", "Toyota", "Corolla", 40m),
        new Car("C2", "Skoda", "Octavia", 50m),
        new Car("C3", "Renault", "Clio", 35m),
        new Truck("T1", "Ford", "Transit", 90m, 25m),
        new Truck("T2", "Mercedes", "Sprinter", 110m, 30m)
    ];

    public IReadOnlyList<Vehicle> GetAll() => _vehicles.AsReadOnly();

    public Vehicle? FindById(string id) =>
        _vehicles.FirstOrDefault(v => v.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

    public void Update(Vehicle vehicle)
    {
        // In memory, the object is already updated by reference.
        // A database implementation would save changes here.
    }
}
