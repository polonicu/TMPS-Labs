using CarRentalCli.Patterns;

namespace CarRentalCli.Domain;

/// <summary>
/// Base class for all rentable vehicles. It is also the STATE context: it holds the current state
/// and forwards Rent/Return/maintenance calls to it. It is also the OBSERVER subject: every
/// state change is announced to the subscribed observers.
/// Liskov rule: any subclass must be usable wherever a Vehicle is expected,
/// so CalculateRentalCost must return a positive amount for any valid day count.
/// </summary>
public abstract class Vehicle : IVehicleSubject
{
    private readonly List<IVehicleObserver> _observers = [];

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
    public IVehicleState State { get; private set; } = new AvailableState();
    public bool IsAvailable => State.IsAvailable;

    public void Rent() => State.Rent(this);
    public void Return() => State.Return(this);
    public void SendToMaintenance() => State.SendToMaintenance(this);
    public void FinishMaintenance() => State.FinishMaintenance(this);

    internal void TransitionTo(IVehicleState next)
    {
        string from = State.Name;
        State = next;
        Notify(from, next.Name);
    }

    public void Subscribe(IVehicleObserver observer)
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void Unsubscribe(IVehicleObserver observer) => _observers.Remove(observer);

    private void Notify(string from, string to)
    {
        // Iterate over a copy so an observer may unsubscribe itself while being notified.
        foreach (var observer in _observers.ToList())
            observer.OnStateChanged(this, from, to);
    }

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
        $"{Id}: {Make} {Model} ({Category}) - {DailyRate:F2}/day - {State.Name.ToLowerInvariant()}";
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
