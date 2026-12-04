using CarRentalCli.Abstractions;
using CarRentalCli.Models;
using CarRentalCli.Pricing;
using CarRentalCli.Security;

namespace CarRentalCli.Demo;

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
