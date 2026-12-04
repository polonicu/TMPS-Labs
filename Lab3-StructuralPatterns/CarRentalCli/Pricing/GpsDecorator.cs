namespace CarRentalCli.Pricing;

/// <summary>DECORATOR: Concrete Decorator. A GPS navigator, charged per day.</summary>
[QuoteExtra("gps", "GPS navigator")]
public class GpsDecorator : QuoteDecorator
{
    public GpsDecorator(IPriceQuote inner) : base(inner) { }

    protected override decimal ExtraCost => 4m * Days;
}
