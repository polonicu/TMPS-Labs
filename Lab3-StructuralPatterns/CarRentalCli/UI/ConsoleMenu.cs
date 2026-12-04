using CarRentalCli.Abstractions;
using CarRentalCli.Pricing;
using CarRentalCli.Security;

namespace CarRentalCli.UI;

/// <summary>
/// Handles user input and output only. All rules live in RentalService.
/// </summary>
public class ConsoleMenu
{
    private const string Divider = "==========================================";
    private const string ThinDivider = "------------------------------------------";

    private readonly IRentalService _rentalService;
    private readonly ExtrasCatalog _extras;
    private readonly Session _session;

    public ConsoleMenu(IRentalService rentalService, ExtrasCatalog extras, Session session)
    {
        _rentalService = rentalService;
        _extras = extras;
        _session = session;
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
                case "4":
                    SwitchUser();
                    break;
                case "0":
                    running = false;
                    break;
                default:
                    PrintError("Unknown option. Please choose 0, 1, 2, 3 or 4.");
                    break;
            }

            if (running)
                PressEnterToContinue();
        }

        Console.WriteLine();
        Console.WriteLine("Goodbye!");
    }

    private void ShowMainMenu()
    {
        Console.WriteLine();
        Console.WriteLine(Divider);
        Console.WriteLine("                     CAR RENTAL");
        Console.WriteLine($"  Signed in as {_session.Name} ({_session.Role})");
        Console.WriteLine(Divider);
        Console.WriteLine("  1. Show available vehicles");
        Console.WriteLine("  2. Rent a vehicle");
        Console.WriteLine("  3. Return a vehicle (clerk only)");
        Console.WriteLine("  4. Switch user");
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

        Console.WriteLine("Extras: " + string.Join(", ", _extras.Available.Select(e => $"{e.Code} = {e.Label}")));
        string[] extras = ReadInput("Extra codes, comma separated (Enter for none): ")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        try
        {
            _rentalService.Rent(id, days, extras);
            Console.WriteLine();
            Console.WriteLine("Rental confirmed.");
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException or ArgumentException or UnauthorizedAccessException)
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
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException or UnauthorizedAccessException)
        {
            PrintError(ex.Message);
        }
    }

    private void SwitchUser()
    {
        Console.WriteLine("SWITCH USER");
        Console.WriteLine(ThinDivider);

        string role = ReadInput("Role (customer / clerk): ");

        if (Enum.TryParse(role, ignoreCase: true, out Role parsed) && Enum.IsDefined(parsed))
            _session.SignInAs(parsed == Role.Clerk ? "clerk" : "guest", parsed);
        else
            PrintError("Unknown role.");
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
