namespace CarRentalCli.Models;

/// <summary>
/// A truck with a flat insurance fee added to every rental.
/// It still honours the Vehicle contract: the cost is positive for any valid day count.
/// </summary>
public class Truck : Vehicle
{
    private readonly decimal _insuranceFee;

    public Truck(string id, string make, string model, decimal dailyRate, decimal insuranceFee)
        : base(id, make, model, dailyRate)
    {
        if (insuranceFee < 0)
            throw new ArgumentOutOfRangeException(nameof(insuranceFee), "Insurance fee cannot be negative.");

        _insuranceFee = insuranceFee;
    }

    public override string Category => "Truck";

    public override decimal CalculateRentalCost(int days)
    {
        // Keep the base validation and the base pricing, then add the fee.
        return base.CalculateRentalCost(days) + _insuranceFee;
    }
}
