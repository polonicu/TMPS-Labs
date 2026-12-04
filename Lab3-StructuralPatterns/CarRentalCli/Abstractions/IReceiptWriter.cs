using CarRentalCli.Models;
using CarRentalCli.Pricing;

namespace CarRentalCli.Abstractions;

/// <summary>
/// Output abstraction. RentalService only knows that a receipt can be written,
/// not whether it goes to the console, a file, or an email.
/// </summary>
public interface IReceiptWriter
{
    void Write(Vehicle vehicle, int days, IPriceQuote quote);
}
