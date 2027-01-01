using EduRideCode.BL;

namespace EduRideCode.Tests;

public class ETACalculatorTests
{
    private readonly ETACalculator _eta = new(new FakeLogger());

    [Theory]
    [InlineData(30, 60, 30)]
    [InlineData(15, 30, 30)]
    [InlineData(10, 30, 20)]
    [InlineData(0, 30, 0)]
    [InlineData(-5, 30, 0)]
    [InlineData(10, 0, 0)]
    [InlineData(10, -20, 0)]
    public void CalculateETA_ReturnsExpectedMinutes(int distanceKm, int speedKmh, int expectedMinutes)
    {
        Assert.Equal(expectedMinutes, _eta.CalculateETA(distanceKm, speedKmh));
    }

    [Fact]
    public void CalculateETAWithTraffic_NonPositiveFactor_DefaultsToOne()
    {
        Assert.Equal(20, _eta.CalculateETAWithTraffic(10, 30, 0));
        Assert.Equal(20, _eta.CalculateETAWithTraffic(10, 30, -1));
        Assert.Equal(30, _eta.CalculateETAWithTraffic(10, 30, 1.5));
    }

    [Theory]
    [InlineData(0, "Arriving now")]
    [InlineData(25, "25 minutes")]
    [InlineData(60, "1 hour")]
    [InlineData(90, "1 hour 30 minutes")]
    [InlineData(120, "2 hours")]
    public void GetFormattedETA_FormatsProperly(int minutes, string expected)
    {
        Assert.Equal(expected, _eta.GetFormattedETA(minutes));
    }

    [Fact]
    public void IsBusLate_ComparesScheduledAndActual()
    {
        Assert.True(_eta.IsBusLate(10, 15));
        Assert.False(_eta.IsBusLate(15, 10));
        Assert.False(_eta.IsBusLate(10, 10));
    }

    [Theory]
    [InlineData(1, 35)]
    [InlineData(2, 30)]
    [InlineData(3, 25)]
    [InlineData(99, 30)]
    public void GetAverageSpeedForRoute_ReturnsExpectedSpeed(int routeId, int expectedSpeed)
    {
        Assert.Equal(expectedSpeed, _eta.GetAverageSpeedForRoute(routeId));
    }
}
