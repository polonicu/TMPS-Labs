using CarRentalCli.Abstractions;
using CarRentalCli.Models;
using CarRentalCli.Pricing;

namespace CarRentalCli.Output;

/// <summary>
/// Uses the Builder to create a receipt, then prints it to the console.
/// </summary>
public class ConsoleReceiptWriter : IReceiptWriter
{
    public void Write(Vehicle vehicle, int days, IPriceQuote quote)
    {
        Receipt receipt = new ReceiptBuilder()
            .ForVehicle(vehicle)
            .ForDays(days)
            .WithQuote(quote)
            .Build();

        Console.WriteLine();
        Console.WriteLine(receipt.Render());
    }
}
