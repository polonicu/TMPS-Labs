namespace CarRentalCli.Models;

/// <summary>
/// A standard passenger car. Uses the default pricing from Vehicle unchanged.
/// </summary>
public class Car : Vehicle
{
    public Car(string id, string make, string model, decimal dailyRate)
        : base(id, make, model, dailyRate)
    {
    }

    public override string Category => "Car";
}
