using CarRentalCli.Services;

namespace CarRentalCli.UI;

/// <summary>
/// Handles user input and output only. All rules live in RentalService.
/// </summary>
public class ConsoleMenu
{
    private const string Divider = "==========================================";
    private const string ThinDivider = "------------------------------------------";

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
            ShowMainMenu();
            string choice = ReadInput("Choose an option: ");
            Console.WriteLine();

            switch (choice)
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
                    PrintError("Unknown option. Please choose 0, 1, 2 or 3.");
                    break;
            }

            if (running)
                PressEnterToContinue();
        }

        Console.WriteLine();
        Console.WriteLine("Goodbye!");
    }

    private static void ShowMainMenu()
    {
        Console.WriteLine();
        Console.WriteLine(Divider);
        Console.WriteLine("                     CAR RENTAL");
        Console.WriteLine(Divider);
        Console.WriteLine("  1. Show available vehicles");
        Console.WriteLine("  2. Rent a vehicle");
        Console.WriteLine("  3. Return a vehicle");
        Console.WriteLine("  0. Exit");
        Console.WriteLine(Divider);
    }

    private void ShowAvailable()
    {
        Console.WriteLine("AVAILABLE VEHICLES");
        Console.WriteLine(ThinDivider);

        var vehicles = _rentalService.GetAvailableVehicles();

        if (vehicles.Count == 0)
        {
            Console.WriteLine("No vehicles available right now.");
            return;
        }

        foreach (var vehicle in vehicles)
            Console.WriteLine($"  {vehicle}");
    }

    private void Rent()
    {
        Console.WriteLine("RENT A VEHICLE");
        Console.WriteLine(ThinDivider);

        string id = ReadInput("Vehicle ID: ");

        if (!int.TryParse(ReadInput("Number of days: "), out int days))
        {
            PrintError("Please enter a whole number of days.");
            return;
        }

        try
        {
            _rentalService.Rent(id, days);
            Console.WriteLine();
            Console.WriteLine("Rental confirmed.");
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException or ArgumentOutOfRangeException)
        {
            PrintError(ex.Message);
        }
    }

    private void Return()
    {
        Console.WriteLine("RETURN A VEHICLE");
        Console.WriteLine(ThinDivider);

        string id = ReadInput("Vehicle ID: ");

        try
        {
            _rentalService.Return(id);
            Console.WriteLine();
            Console.WriteLine("Vehicle returned. Thank you!");
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException)
        {
            PrintError(ex.Message);
        }
    }

    private static string ReadInput(string prompt)
    {
        Console.Write(prompt);
        return (Console.ReadLine() ?? string.Empty).Trim();
    }

    private static void PrintError(string message)
    {
        Console.WriteLine();
        Console.WriteLine($"[!] {message}");
    }

    private static void PressEnterToContinue()
    {
        Console.WriteLine();
        Console.Write("Press Enter to continue...");
        Console.ReadLine();
    }
}
