namespace CarRentalCli.Domain;

/// <summary>
/// Base class for all rentable vehicles.
/// Liskov rule: any subclass must be usable wherever a Vehicle is expected,
/// so CalculateRentalCost must return a positive amount for any valid day count.
/// </summary>
public abstract class Vehicle
{
    protected Vehicle(string id, string make, string model, decimal dailyRate)
    {
        if (dailyRate <= 0)
            throw new ArgumentOutOfRangeException(nameof(dailyRate), "Daily rate must be positive.");

        Id = id;
        Make = make;
        Model = model;
        DailyRate = dailyRate;
    }

    public string Id { get; }
    public string Make { get; }
    public string Model { get; }
    public decimal DailyRate { get; }
    public bool IsAvailable { get; set; } = true;

    public abstract string Category { get; }

    /// <summary>
    /// Default pricing: daily rate times number of days.
    /// Subclasses may change how the price is computed, but must keep the same contract.
    /// </summary>
    public virtual decimal CalculateRentalCost(int days)
    {
        if (days < 1)
            throw new ArgumentOutOfRangeException(nameof(days), "A rental must be at least one day.");

        return DailyRate * days;
    }

    public override string ToString() =>
        $"{Id}: {Make} {Model} ({Category}) - {DailyRate:F2}/day - {(IsAvailable ? "available" : "rented")}";
}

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
