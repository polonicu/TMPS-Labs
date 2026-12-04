using CarRentalCli.Abstractions;
using CarRentalCli.Models;

namespace CarRentalCli.Output;

/// <summary>
/// Uses the Builder to create a receipt, then prints it to the console.
/// </summary>
public class ConsoleReceiptWriter : IReceiptWriter
{
    public void Write(Vehicle vehicle, int days, decimal total)
    {
        Receipt receipt = new ReceiptBuilder()
            .ForVehicle(vehicle)
            .ForDays(days)
            .WithTotal(total)
            .Build();

        Console.WriteLine();
        Console.WriteLine(receipt.Render());
    }
}
