using EduRideCode.BL;
using EduRideCode.Models;
using BusRoute = EduRideCode.Models.Route;

namespace EduRideCode.Tests;

public class ValidatorTests
{
    private readonly Validator _validator = new(new FakeLogger());

    [Theory]
    [InlineData("student@eduride.edu.pk", true)]
    [InlineData("admin@example.com", true)]
    [InlineData("", false)]
    [InlineData("not-an-email", false)]
    [InlineData("bad@", false)]
    public void IsValidEmail_ReturnsExpected(string email, bool expected)
    {
        Assert.Equal(expected, _validator.isValidEmail(email));
    }

    [Theory]
    [InlineData("03001234567", true)]
    [InlineData("0300123456", false)]
    [InlineData("030012345678", false)]
    [InlineData("0300-123456", false)]
    [InlineData("", false)]
    public void IsValidPhoneNumber_ReturnsExpected(string phone, bool expected)
    {
        Assert.Equal(expected, _validator.isValidPhoneNumber(phone));
    }

    [Theory]
    [InlineData("CS-2023-001", true)]
    [InlineData("12345", true)]
    [InlineData("1234", false)]
    [InlineData("", false)]
    public void IsValidRegistrationNumber_ReturnsExpected(string regNum, bool expected)
    {
        Assert.Equal(expected, _validator.isValidRegistrationNumber(regNum));
    }

    [Theory]
    [InlineData(21, true)]
    [InlineData(40, true)]
    [InlineData(60, true)]
    [InlineData(20, false)]
    [InlineData(61, false)]
    public void IsValidDriverAge_ReturnsExpected(int age, bool expected)
    {
        Assert.Equal(expected, _validator.isValidDriverAge(age));
    }

    [Fact]
    public void ValidateBus_ValidBus_Passes()
    {
        var bus = new Bus { BusNumber = "BUS-101", Capacity = 40, CurrentOccupancy = 25 };
        var result = _validator.ValidateBus(bus);
        Assert.True(result.IsValid);
    }

    [Fact]
    public void ValidateBus_OccupancyExceedsCapacity_Fails()
    {
        var bus = new Bus { BusNumber = "BUS-101", Capacity = 30, CurrentOccupancy = 35 };
        var result = _validator.ValidateBus(bus);
        Assert.False(result.IsValid);
        Assert.Contains("CurrentOccupancy", result.GetAllFields());
    }

    [Fact]
    public void ValidateRouteMerge_SameRouteOrDifferentShift_Fails()
    {
        var r1 = new BusRoute { RouteId = 1, Shift = "Morning" };
        var r2 = new BusRoute { RouteId = 2, Shift = "Evening" };

        Assert.False(_validator.ValidateRouteMerge(r1, r1).IsValid);
        Assert.False(_validator.ValidateRouteMerge(r1, r2).IsValid);
    }

    [Fact]
    public void ValidateRouteMerge_DifferentRoutesSameShift_Passes()
    {
        var r1 = new BusRoute { RouteId = 1, Shift = "Morning" };
        var r2 = new BusRoute { RouteId = 2, Shift = "Morning" };

        Assert.True(_validator.ValidateRouteMerge(r1, r2).IsValid);
    }
}
