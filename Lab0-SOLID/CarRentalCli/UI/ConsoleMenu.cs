using CarRentalCli.Services;

namespace CarRentalCli.UI;

/// <summary>
/// Handles user input and output only. All rules live in RentalService.
/// </summary>
public class ConsoleMenu
{
    private readonly RentalService _rentalService;

    public ConsoleMenu(RentalService rentalService)
    {
        _rentalService = rentalService;
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("=== TMPS Car Rental ===");
            Console.WriteLine("1. Show available vehicles");
            Console.WriteLine("2. Rent a vehicle");
            Console.WriteLine("3. Return a vehicle");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    ShowAvailable();
                    break;
                case "2":
                    Rent();
                    break;
                case "3":
                    Return();
                    break;
                case "0":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Unknown option.");
                    break;
            }
        }
    }

    private void ShowAvailable()
    {
        var vehicles = _rentalService.GetAvailableVehicles();

        if (vehicles.Count == 0)
        {
            Console.WriteLine("No vehicles available.");
            return;
        }

        foreach (var vehicle in vehicles)
            Console.WriteLine(vehicle);
    }

    private void Rent()
    {
        Console.Write("Vehicle ID: ");
        string? id = Console.ReadLine()?.Trim();

        Console.Write("Number of days: ");
        if (!int.TryParse(Console.ReadLine(), out int days))
        {
            Console.WriteLine("Please enter a whole number of days.");
            return;
        }

        try
        {
            _rentalService.Rent(id ?? string.Empty, days);
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException or ArgumentOutOfRangeException)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private void Return()
    {
        Console.Write("Vehicle ID: ");
        string? id = Console.ReadLine()?.Trim();

        try
        {
            _rentalService.Return(id ?? string.Empty);
            Console.WriteLine("Vehicle returned.");
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
