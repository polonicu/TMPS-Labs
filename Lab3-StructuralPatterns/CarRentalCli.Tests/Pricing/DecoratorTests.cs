using CarRentalCli.Models;
using CarRentalCli.Pricing;

namespace CarRentalCli.Tests.Pricing;

public class DecoratorTests
{
    private static Car Corolla() => new("C1", "Toyota", "Corolla", 40m);

    [Fact]
    public void Each_decorator_adds_its_own_cost_to_the_wrapped_quote()
    {
        IPriceQuote plain = new BaseQuote(Corolla(), 3);
        IPriceQuote withGps = new GpsDecorator(plain);

        Assert.Equal(120m, plain.Total);
        Assert.Equal(132m, withGps.Total);
    }

    [Fact]
    public void Decorators_can_be_stacked_in_any_order_with_the_same_total()
    {
        var car = Corolla();

        IPriceQuote a = new FullInsuranceDecorator(new ChildSeatDecorator(new GpsDecorator(new BaseQuote(car, 3))));
        IPriceQuote b = new GpsDecorator(new FullInsuranceDecorator(new ChildSeatDecorator(new BaseQuote(car, 3))));

        Assert.Equal(120m + 12m + 15m + 24m, a.Total);
        Assert.Equal(a.Total, b.Total);
    }

    [Fact]
    public void Lines_list_the_base_price_and_every_extra_in_wrapping_order()
    {
        IPriceQuote quote = new ChildSeatDecorator(new GpsDecorator(new BaseQuote(Corolla(), 2)));

        Assert.Equal(3, quote.Lines.Count);
        Assert.Contains("Toyota Corolla", quote.Lines[0]);
        Assert.Contains("GPS navigator", quote.Lines[1]);
        Assert.Contains("Child seat", quote.Lines[2]);
    }

    [Fact]
    public void Catalog_finds_every_marked_decorator_without_being_edited()
    {
        var codes = new ExtrasCatalog().Available.Select(e => e.Code).ToList();

        Assert.Contains("gps", codes);
        Assert.Contains("seat", codes);
        Assert.Contains("ins", codes);
    }

    [Fact]
    public void Catalog_builds_the_stack_from_codes_and_rejects_unknown_codes()
    {
        var catalog = new ExtrasCatalog();

        Assert.Equal(132m, catalog.Quote(Corolla(), 3, ["GPS"]).Total);
        Assert.Throws<ArgumentException>(() => catalog.Quote(Corolla(), 3, ["jetpack"]));
    }
}
