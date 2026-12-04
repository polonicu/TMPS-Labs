namespace CarRentalCli.Pricing;

/// <summary>
/// Marks a decorator as a rental extra the customer can pick. ExtrasCatalog finds
/// marked classes by itself, so a new extra is a new class and nothing else.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class QuoteExtraAttribute : Attribute
{
    public QuoteExtraAttribute(string code, string label)
    {
        Code = code;
        Label = label;
    }

    public string Code { get; }
    public string Label { get; }
}
