namespace CarRentalCli.Pricing;

/// <summary>DECORATOR: Concrete Decorator. A child seat, one flat fee per rental.</summary>
[QuoteExtra("seat", "Child seat")]
public class ChildSeatDecorator : QuoteDecorator
{
    public ChildSeatDecorator(IPriceQuote inner) : base(inner) { }

    protected override decimal ExtraCost => 15m;
}
