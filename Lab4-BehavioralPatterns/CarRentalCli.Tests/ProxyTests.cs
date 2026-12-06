using CarRentalCli.Domain;
using CarRentalCli.Patterns;

namespace CarRentalCli.Tests;

public class ProxyTests
{
    private class SpyService : IRentalService
    {
        public List<string> Calls { get; } = [];

        public IReadOnlyList<Vehicle> GetFleet() => [];

        public decimal Rent(string vehicleId, int days, IReadOnlyCollection<string>? extras = null)
        {
            Calls.Add($"rent {vehicleId} {days}");
            return 99m;
        }

        public void Return(string vehicleId) => Calls.Add($"return {vehicleId}");
        public void CancelRental(string vehicleId) => Calls.Add($"cancel {vehicleId}");
        public void Reinstate(string vehicleId) => Calls.Add($"reinstate {vehicleId}");
        public void SendToMaintenance(string vehicleId) => Calls.Add($"maintenance {vehicleId}");
        public void FinishMaintenance(string vehicleId) => Calls.Add($"finish {vehicleId}");
    }

    [Fact]
    public void Customer_cannot_return_a_vehicle_and_the_real_service_is_never_called()
    {
        var spy = new SpyService();
        IRentalService proxy = new AuthorizingRentalProxy(spy, new Session("guest", Role.Customer));

        Assert.Throws<UnauthorizedAccessException>(() => proxy.Return("C1"));
        Assert.Empty(spy.Calls);
    }

    [Fact]
    public void Clerk_can_return_and_the_call_reaches_the_real_service_unchanged()
    {
        var spy = new SpyService();
        IRentalService proxy = new AuthorizingRentalProxy(spy, new Session("clerk", Role.Clerk));

        proxy.Return("C1");

        Assert.Equal(["return C1"], spy.Calls);
    }

    [Fact]
    public void Customer_can_rent_and_gets_the_real_result_back()
    {
        var spy = new SpyService();
        IRentalService proxy = new AuthorizingRentalProxy(spy, new Session("guest", Role.Customer));

        Assert.Equal(99m, proxy.Rent("C1", 2));
        Assert.Equal(["rent C1 2"], spy.Calls);
    }

    [Fact]
    public void Customer_cannot_manage_maintenance_but_can_cancel_their_own_rental()
    {
        var spy = new SpyService();
        IRentalService proxy = new AuthorizingRentalProxy(spy, new Session("guest", Role.Customer));

        Assert.Throws<UnauthorizedAccessException>(() => proxy.SendToMaintenance("C1"));
        Assert.Throws<UnauthorizedAccessException>(() => proxy.FinishMaintenance("C1"));
        proxy.CancelRental("C1");

        Assert.Equal(["cancel C1"], spy.Calls);
    }

    [Fact]
    public void Proxy_follows_a_role_change_made_while_running()
    {
        var spy = new SpyService();
        var session = new Session("guest", Role.Customer);
        IRentalService proxy = new AuthorizingRentalProxy(spy, session);

        Assert.Throws<UnauthorizedAccessException>(() => proxy.Return("C1"));
        session.SignInAs("clerk", Role.Clerk);
        proxy.Return("C1");

        Assert.Single(spy.Calls);
    }
}
