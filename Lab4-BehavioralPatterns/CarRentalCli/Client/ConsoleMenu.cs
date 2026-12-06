using CarRentalCli.Domain;
using CarRentalCli.Patterns;

namespace CarRentalCli.Client;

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
    private readonly CommandInvoker _invoker;

    public ConsoleMenu(IRentalService rentalService, ExtrasCatalog extras, Session session, CommandInvoker invoker)
    {
        _invoker = invoker;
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
                    ShowFleet();
                    break;
                case "2":
                    Rent();
                    break;
                case "3":
                    Return();
                    break;
                case "4":
                    Maintenance(send: true);
                    break;
                case "5":
                    Maintenance(send: false);
                    break;
                case "6":
                    Undo();
                    break;
                case "7":
                    ShowHistory();
                    break;
                case "8":
                    SwitchUser();
                    break;
                case "0":
                    running = false;
                    break;
                default:
                    PrintError("Unknown option. Please choose a number from the menu.");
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
        Console.WriteLine("  1. Show all vehicles");
        Console.WriteLine("  2. Rent a vehicle");
        Console.WriteLine("  3. Return a vehicle (clerk only)");
        Console.WriteLine("  4. Send a vehicle to maintenance (clerk only)");
        Console.WriteLine("  5. Finish maintenance (clerk only)");
        Console.WriteLine("  6. Undo the last action");
        Console.WriteLine("  7. Show action history");
        Console.WriteLine("  8. Switch user");
        Console.WriteLine("  0. Exit");
        Console.WriteLine(Divider);
    }

    private void ShowFleet()
    {
        Console.WriteLine("ALL VEHICLES");
        Console.WriteLine(ThinDivider);

        var vehicles = _rentalService.GetFleet();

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
            _invoker.Run(new RentCommand(_rentalService, id, days, extras));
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
            _invoker.Run(new ReturnCommand(_rentalService, id));
            Console.WriteLine();
            Console.WriteLine("Vehicle returned. Thank you!");
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException or UnauthorizedAccessException)
        {
            PrintError(ex.Message);
        }
    }

    private void Maintenance(bool send)
    {
        Console.WriteLine(send ? "SEND TO MAINTENANCE" : "FINISH MAINTENANCE");
        Console.WriteLine(ThinDivider);

        string id = ReadInput("Vehicle ID: ");

        try
        {
            _invoker.Run(send
                ? new SendToMaintenanceCommand(_rentalService, id)
                : new FinishMaintenanceCommand(_rentalService, id));
            Console.WriteLine();
            Console.WriteLine("Done.");
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException or UnauthorizedAccessException)
        {
            PrintError(ex.Message);
        }
    }

    private void Undo()
    {
        Console.WriteLine("UNDO");
        Console.WriteLine(ThinDivider);

        try
        {
            string? undone = _invoker.UndoLast();
            Console.WriteLine(undone is null ? "Nothing to undo." : $"Undone: {undone}");
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException or UnauthorizedAccessException)
        {
            PrintError(ex.Message);
        }
    }

    private void ShowHistory()
    {
        Console.WriteLine("ACTION HISTORY (oldest first)");
        Console.WriteLine(ThinDivider);

        if (_invoker.History.Count == 0)
            Console.WriteLine("No actions yet.");

        foreach (string description in _invoker.History)
            Console.WriteLine($"  {description}");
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
