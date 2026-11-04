using CarRentalCli.Abstractions;
using CarRentalCli.Models;

namespace CarRentalCli.Output;

/// <summary>
/// Writes receipts to the console. A file-based writer could replace this without changing RentalService.
/// </summary>
public class ConsoleReceiptWriter : IReceiptWriter
{
    public void Write(Vehicle vehicle, int days, decimal total)
    {
        Console.WriteLine();
        Console.WriteLine("----- RECEIPT -----");
        Console.WriteLine($"Vehicle: {vehicle.Make} {vehicle.Model} ({vehicle.Id})");
        Console.WriteLine($"Type:    {vehicle.Category}");
        Console.WriteLine($"Days:    {days}");
        Console.WriteLine($"Total:   {total:F2}");
        Console.WriteLine("-------------------");
    }
}
