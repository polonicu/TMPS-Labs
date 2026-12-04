namespace CarRentalCli.Security;

/// <summary>Who is using the application right now. The proxy asks this on every call.</summary>
public interface ICurrentUser
{
    string Name { get; }
    Role Role { get; }
}
