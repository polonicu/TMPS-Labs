using CarRentalCli.Abstractions;
using CarRentalCli.Models;

namespace CarRentalCli.Security;

/// <summary>
/// PROXY (protection proxy).
/// Stands in for the real IRentalService with the same interface. It checks the user's role and
/// only then delegates. Customers may browse and rent; only clerks may take a vehicle back.
/// Allowed calls pass through unchanged, so RentalService has no security code in it.
/// </summary>
public class AuthorizingRentalProxy : IRentalService
{
    private readonly IRentalService _inner;
    private readonly ICurrentUser _user;

    public AuthorizingRentalProxy(IRentalService inner, ICurrentUser user)
    {
        _inner = inner;
        _user = user;
    }

    public IReadOnlyList<Vehicle> GetAvailableVehicles() => _inner.GetAvailableVehicles();

    public decimal Rent(string vehicleId, int days, IReadOnlyCollection<string>? extras = null) =>
        _inner.Rent(vehicleId, days, extras);

    public void Return(string vehicleId)
    {
        Require(Role.Clerk, "return a vehicle");
        _inner.Return(vehicleId);
    }

    private void Require(Role needed, string action)
    {
        if (_user.Role != needed)
            throw new UnauthorizedAccessException($"{_user.Name} ({_user.Role}) is not allowed to {action}. Needs role {needed}.");
    }
}
