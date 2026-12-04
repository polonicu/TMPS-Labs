using System.Text;

namespace CarRentalCli.Output;

/// <summary>
/// The finished product of ReceiptBuilder. It is created only through the builder,
/// so every receipt that exists is complete.
/// </summary>
public class Receipt
{
    public Receipt(string companyName, string vehicle, string category, int days, decimal total, string currency, IReadOnlyList<string> lines)
    {
        CompanyName = companyName;
        Vehicle = vehicle;
        Category = category;
        Days = days;
        Total = total;
        Currency = currency;
        Lines = lines;
    }

    public string CompanyName { get; }
    public string Vehicle { get; }
    public string Category { get; }
    public int Days { get; }
    public decimal Total { get; }
    public string Currency { get; }
    public IReadOnlyList<string> Lines { get; }

    public string Render()
    {
        const string divider = "------------------------------------------";

        var sb = new StringBuilder();
        sb.AppendLine(divider);
        sb.AppendLine($"  {CompanyName.ToUpperInvariant()} - RECEIPT");
        sb.AppendLine(divider);
        sb.AppendLine($"  Vehicle:  {Vehicle}");
        sb.AppendLine($"  Type:     {Category}");
        sb.AppendLine($"  Days:     {Days}");
        foreach (string line in Lines)
            sb.AppendLine($"    - {line}");
        sb.AppendLine($"  Total:    {Total:F2} {Currency}");
        sb.Append(divider);
        return sb.ToString();
    }
}
