namespace CarRentalCli.Pricing;

/// <summary>DECORATOR: Concrete Decorator. Full insurance, charged per day.</summary>
[QuoteExtra("ins", "Full insurance")]
public class FullInsuranceDecorator : QuoteDecorator
{
    public FullInsuranceDecorator(IPriceQuote inner) : base(inner) { }

    protected override decimal ExtraCost => 8m * Days;
}
