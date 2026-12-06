using System.Reflection;
using CarRentalCli.Domain;

namespace CarRentalCli.Patterns;

/// <summary>
/// Builds a decorated quote from extra codes. It scans the assembly for QuoteDecorator classes
/// marked with [QuoteExtra], so adding an extra never edits this class (open/closed).
/// </summary>
public class ExtrasCatalog
{
    private readonly Dictionary<string, (string Label, Type Type)> _extras;

    public ExtrasCatalog()
    {
        _extras = typeof(ExtrasCatalog).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && t.IsSubclassOf(typeof(QuoteDecorator)))
            .Select(t => (Type: t, Attr: t.GetCustomAttribute<QuoteExtraAttribute>()))
            .Where(x => x.Attr is not null)
            .ToDictionary(x => x.Attr!.Code, x => (x.Attr!.Label, x.Type), StringComparer.OrdinalIgnoreCase);
    }

    public IEnumerable<(string Code, string Label)> Available =>
        _extras.Select(e => (e.Key, e.Value.Label)).OrderBy(e => e.Key);

    public IPriceQuote Quote(Vehicle vehicle, int days, IEnumerable<string>? extraCodes = null)
    {
        IPriceQuote quote = new BaseQuote(vehicle, days);

        foreach (string code in extraCodes ?? [])
        {
            if (!_extras.TryGetValue(code, out var extra))
                throw new ArgumentException($"Unknown extra '{code}'.", nameof(extraCodes));

            quote = (IPriceQuote)Activator.CreateInstance(extra.Type, quote)!;
        }

        return quote;
    }
}
