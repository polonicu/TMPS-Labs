namespace CarRentalCli.Domain;

/// <summary>
/// SINGLETON
/// Only one instance exists for the whole application. Anyone who needs
/// company settings asks for CompanyConfig.Instance and gets the same object.
/// Lazy&lt;T&gt; makes creation thread-safe and delays it until first use.
/// </summary>
public sealed class CompanyConfig
{
    private static readonly Lazy<CompanyConfig> _instance = new(() => new CompanyConfig());

    // Private constructor: nobody outside this class can call "new CompanyConfig()".
    private CompanyConfig()
    {
        Name = "TMPS Car Rental";
        Address = "Chisinau, Moldova";
        Currency = "MDL";
    }

    public static CompanyConfig Instance => _instance.Value;

    public string Name { get; }
    public string Address { get; }
    public string Currency { get; }
}
