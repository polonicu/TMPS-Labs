namespace CarRentalCli.Pricing;

/// <summary>
/// DECORATOR: Component.
/// The common interface of a plain price and of every price wrapped by extras.
/// Client code (RentalService, receipts) only ever sees this interface.
/// </summary>
public interface IPriceQuote
{
    int Days { get; }
    decimal Total { get; }
    IReadOnlyList<string> Lines { get; }
}
