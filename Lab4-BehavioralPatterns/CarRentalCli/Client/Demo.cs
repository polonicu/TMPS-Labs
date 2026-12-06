using CarRentalCli.Domain;
using CarRentalCli.Patterns;

namespace CarRentalCli.Client;

/// <summary>
/// A scripted run (dotnet run -- --demo) that shows every pattern and one path through all of them:
/// client -> Proxy -> RentalService -> Decorators -> Builder receipt -> Adapter -> CSV file.
/// </summary>
public class StructuralDemo
{
    private readonly IRentalService _service;
    private readonly Session _session;
    private readonly ExtrasCatalog _extras;
    private readonly Vehicle _sampleVehicle;
    private readonly string _csvPath;

    public StructuralDemo(IRentalService service, Session session, ExtrasCatalog extras, Vehicle sampleVehicle, string csvPath)
    {
        _service = service;
        _session = session;
        _extras = extras;
        _sampleVehicle = sampleVehicle;
        _csvPath = csvPath;
    }

    public void Run()
    {
        Section("1. DECORATOR: stack extras on a price, in any order");
        IPriceQuote a = _extras.Quote(_sampleVehicle, 3, ["gps", "seat"]);
        IPriceQuote b = _extras.Quote(_sampleVehicle, 3, ["seat", "gps"]);
        a.Lines.ToList().ForEach(l => Console.WriteLine("  " + l));
        Console.WriteLine($"  gps+seat total = {a.Total:F2}, seat+gps total = {b.Total:F2}");

        Section("2. PROXY: the role decides what reaches the real service");
        _session.SignInAs("guest", Role.Customer);
        Try("customer returns T1", () => _service.Return("T1"));
        _session.SignInAs("clerk", Role.Clerk);
        Console.WriteLine($"  now signed in as {_session.Name} ({_session.Role})");

        Section("3. ALL TOGETHER: Proxy -> RentalService -> Decorators -> Receipt builder -> Adapter -> CSV");
        decimal total = _service.Rent("T1", 2, ["ins", "gps"]);
        Console.WriteLine($"  Rent returned total {total:F2}");
        _service.Return("T1");
        Console.WriteLine("  T1 returned by the clerk (proxy allowed it)");

        Section($"4. ADAPTER result: {_csvPath}");
        using var file = new FileStream(_csvPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new StreamReader(file);
        Console.WriteLine(reader.ReadToEnd());
    }

    private static void Section(string title)
    {
        Console.WriteLine();
        Console.WriteLine(title);
        Console.WriteLine(new string('-', title.Length));
    }

    private static void Try(string what, Action action)
    {
        try
        {
            action();
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"  {what}: BLOCKED - {ex.Message}");
        }
    }
}

/// <summary>
/// A scripted run that shows the three behavioral patterns and one path through all of them:
/// Command -> Proxy -> RentalService -> State change -> Observers (plus Decorator, Builder and Adapter from earlier labs).
/// </summary>
public class BehavioralDemo
{
    private readonly IRentalService _service;
    private readonly Session _session;
    private readonly CommandInvoker _invoker;
    private readonly IReadOnlyList<Vehicle> _fleet;
    private readonly IVehicleObserver _audit;

    public BehavioralDemo(IRentalService service, Session session, CommandInvoker invoker, IReadOnlyList<Vehicle> fleet, IVehicleObserver audit)
    {
        _service = service;
        _session = session;
        _invoker = invoker;
        _fleet = fleet;
        _audit = audit;
    }

    public void Run()
    {
        _session.SignInAs("clerk", Role.Clerk);
        var car = _fleet[0];

        Section("5. STATE: Available -> Rented -> Available -> Maintenance -> Available");
        car.Rent();
        Try("rent C1 again", () => car.Rent());
        car.Return();
        car.SendToMaintenance();
        Try("rent C1 while in maintenance", () => car.Rent());
        car.FinishMaintenance();

        Section("6. OBSERVER: unsubscribe and subscribe the audit observer at runtime");
        foreach (var vehicle in _fleet) vehicle.Unsubscribe(_audit);
        Console.WriteLine("  audit is unsubscribed, renting and returning C2 prints no audit line:");
        _fleet[1].Rent();
        _fleet[1].Return();
        foreach (var vehicle in _fleet) vehicle.Subscribe(_audit);
        Console.WriteLine("  audit is subscribed again:");
        _fleet[1].Rent();
        _fleet[1].Return();

        Section("7. COMMAND -> PROXY -> SERVICE -> STATE -> OBSERVERS");
        _invoker.Run(new RentCommand(_service, "T1", 2, ["gps"]));
        _invoker.Run(new SendToMaintenanceCommand(_service, "C3"));
        Console.WriteLine("  history: " + string.Join(" | ", _invoker.History));

        Console.WriteLine("  undo twice:");
        Console.WriteLine($"  undone: {_invoker.UndoLast()}");
        Console.WriteLine($"  undone: {_invoker.UndoLast()}");
        Console.WriteLine($"  history now has {_invoker.History.Count} entries");

        Section("8. PROXY still guards the commands");
        _session.SignInAs("guest", Role.Customer);
        Try("customer sends C3 to maintenance", () => _invoker.Run(new SendToMaintenanceCommand(_service, "C3")));
        Console.WriteLine($"  history has {_invoker.History.Count} entries, C3 is {_fleet[2].State.Name}");
    }

    private static void Section(string title)
    {
        Console.WriteLine();
        Console.WriteLine(title);
        Console.WriteLine(new string('-', title.Length));
    }

    private static void Try(string what, Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex) when (ex is InvalidOperationException or UnauthorizedAccessException)
        {
            Console.WriteLine($"  {what}: REJECTED - {ex.Message}");
        }
    }
}
