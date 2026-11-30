
using Tivaro.Domain.Entities;


namespace Tivaro.Domain.Tests;

public class BookingTests
{
    [Fact]
    public void Booking_WithInvalidTime_ThrowsArgumentException()
    {
        //arrange
        var startTime = new DateTime(2026, 1, 2, 15, 0, 0);
        var endTime = new DateTime(2026, 1, 2, 14, 0, 0);

        //Act
        Action action = () => new Booking(
            Guid.NewGuid(),
            startTime,
            endTime);

        //Assert
        Assert.Throws<ArgumentException>(action);
    }
    [Fact]
    public void Reschedule_WithInvalidTime_KeepsOriginalTimes()
    {
        //Arrange
        DateTime expectedStartTime = new DateTime(2026, 12, 1, 14, 0, 0);
        DateTime expectedEndTime = new DateTime(2026, 12, 1, 14, 30, 0);

        var booking = new Booking(
        Guid.NewGuid(),
        expectedStartTime,
        expectedEndTime
        );

        //act
        Action action = () => booking.Reschedule(
        new DateTime(2026, 12, 1, 15, 0, 0),
        new DateTime(2026, 12, 1, 14, 0, 0)
        );

        //Assert
        Assert.Throws<ArgumentException>(action);
        Assert.Equal(expectedStartTime, booking.StartTime);
        Assert.Equal(expectedEndTime, booking.EndTime);
    }

    [Fact]
    public void Reschedule_WithValidTime_UpdatesBookingTimes()
    {

        //Arrange
        DateTime newStartTime = new DateTime(2026, 12, 1, 15, 0, 0);
        DateTime newEndTime = new DateTime(2026, 12, 1, 15, 30, 0);

        var booking = new Booking(
            Guid.NewGuid(),
            new DateTime(2026, 12, 1, 14, 0, 0),
            new DateTime(2026, 12, 1, 14, 30, 0)
            );

        //Act
        booking.Reschedule(newStartTime, newEndTime);

        //Assert
        Assert.Equal(newStartTime, booking.StartTime);
        Assert.Equal(newEndTime, booking.EndTime);

    }

    [Theory]
    [InlineData(15, 14)]
    [InlineData(15, 15)]
    [InlineData(18, 19)]
    public void Booking_WithInvalidTimes_ThrowsArgumentException(
    int startHour,
    int endHour)
    {
        // Arrange

        DateTime startTime = new DateTime(2026, 12, 01, startHour, 0, 0  );
        DateTime endTime = new DateTime(2026, 12, 01, endHour, 0, 0  );


        // Act
        Action action = () => new Booking(
            Guid.NewGuid(),
            startTime,
            endTime);

        //Assert
        Assert.Throws<ArgumentException>(action);
    }
}
