using CarRentalCli.Domain;

namespace CarRentalCli.Patterns;

/// <summary>Who is using the application right now. The proxy asks this on every call.</summary>
public interface ICurrentUser
{
    string Name { get; }
    Role Role { get; }
}

public enum Role
{
    Customer,
    Clerk
}

/// <summary>The signed-in user. The role can change while the program runs.</summary>
public class Session : ICurrentUser
{
    public Session(string name, Role role)
    {
        Name = name;
        Role = role;
    }

    public string Name { get; private set; }
    public Role Role { get; private set; }

    public void SignInAs(string name, Role role)
    {
        Name = name;
        Role = role;
    }
}

/// <summary>
/// PROXY (protection proxy).
/// Stands in for the real IRentalService with the same interface. It checks the user's role and
/// only then delegates. Customers may browse and rent; only clerks may take a vehicle back or manage maintenance.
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

    public IReadOnlyList<Vehicle> GetFleet() => _inner.GetFleet();

    public decimal Rent(string vehicleId, int days, IReadOnlyCollection<string>? extras = null) =>
        _inner.Rent(vehicleId, days, extras);

    public void Return(string vehicleId)
    {
        Require(Role.Clerk, "return a vehicle");
        _inner.Return(vehicleId);
    }

    public void CancelRental(string vehicleId) => _inner.CancelRental(vehicleId);

    public void Reinstate(string vehicleId)
    {
        Require(Role.Clerk, "reinstate a rental");
        _inner.Reinstate(vehicleId);
    }

    public void SendToMaintenance(string vehicleId)
    {
        Require(Role.Clerk, "send a vehicle to maintenance");
        _inner.SendToMaintenance(vehicleId);
    }

    public void FinishMaintenance(string vehicleId)
    {
        Require(Role.Clerk, "finish maintenance");
        _inner.FinishMaintenance(vehicleId);
    }

    private void Require(Role needed, string action)
    {
        if (_user.Role != needed)
            throw new UnauthorizedAccessException($"{_user.Name} ({_user.Role}) is not allowed to {action}. Needs role {needed}.");
    }
}
