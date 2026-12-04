using CarRentalCli.Models;

namespace CarRentalCli.Abstractions;

/// <summary>
/// PROXY: Subject.
/// The interface shared by the real RentalService and its access-control proxy.
/// The menu depends on this interface and cannot tell which one it is talking to.
/// </summary>
public interface IRentalService
{
    IReadOnlyList<Vehicle> GetAvailableVehicles();
    decimal Rent(string vehicleId, int days, IReadOnlyCollection<string>? extras = null);
    void Return(string vehicleId);
}
