using CarRentalCli.Models;

namespace CarRentalCli.Abstractions;

/// <summary>
/// ADAPTER: Target.
/// The interface our application wants for keeping a record of finished rentals.
/// </summary>
public interface IRentalLog
{
    void Record(Vehicle vehicle, int days, decimal total);
}
