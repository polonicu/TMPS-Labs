namespace CarRentalCli.Security;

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
