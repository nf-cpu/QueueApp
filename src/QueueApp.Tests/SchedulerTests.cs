using System.Timers;

namespace QueueApp.Tests;

public class SchedulerTests
{
    [Fact]
    public void Book_FreeSlot_IsBooked()
    {
        var scheduler = new Scheduler();
        var result = scheduler.Book(8, 1, 3, 8 * 60);
        Assert.Equal(BookingResult.Booked, result);
    }

    [Fact]
    public void Book_AfterClosing_IsInvalid()
    {
        var scheduler = new Scheduler();
        var result = scheduler.Book(8, 1, 3, 16 * 60);
        Assert.Equal(BookingResult.InvalidSlot, result);
    }

    [Fact]
    public void Book_TakenSlot_JoinsWaitingList()
    {
        var scheduler = new Scheduler();
        var result = scheduler.Book(8, 1, 2, 9 * 60);
        Assert.Equal(BookingResult.AddedToWaitingList, result);
    }

    [Fact]
    public void Book_AppointmentLaterToday_CountsTowardLimit()
    {
        var scheduler = new Scheduler();
        scheduler.Book(8, 1, 1, 14 * 60);
        scheduler.Book(8, 2, 2, 8 * 60);
        var result = scheduler.Book(8, 1, 3, 8 * 60);
        Assert.Equal(BookingResult.LimitReached, result);
    }

    [Fact]
    public void Cancel_WithWaitingList_GivesSlotToFirstInLine()
    {
        var scheduler = new Scheduler();
        scheduler.Book(8, 1, 2, 9 * 60);
        var fee = scheduler.Cancel(1, 2, 9 * 60);
        Assert.Equal(0, fee);
        Assert.Equal(8, scheduler.GetCalendar().FindAt(1, 2, 9 * 60).GetClientId());
    }

    [Fact]
    public void Cancel_NoAppointment_ReturnsMinusOne()
    {
        var scheduler = new Scheduler();
        var fee = scheduler.Cancel(2, 4, 8 * 60);
        Assert.Equal(-1, fee);
    }
    [Fact]
    public void Book_LastSlotOfDay_IsBooked()
    {
        SlotRules rules = new SlotRules();
        // Act
        bool result = rules.IsValidSlot(1, 940);
        Assert.True(result);
    }
    [Fact]
    public void GetTimeText_ShowsHoursAndMinutes()
    {
        var appointment = new Appointment(1, 1, 1, 593);

        string result = appointment.GetTimeText();

        Assert.Equal("09:53", result);

        // Assert
        Assert.Equal("09:53", result);
    }
    [Theory]
    [InlineData(2000, 0)]
    [InlineData(1440, 0)]
    [InlineData(1439, 30)]
    [InlineData(60, 30)]
    [InlineData(0, -1)]
    public void CalculateFee_Tests(int minutesBefore, int expected)
    {
        var policy = new CancellationPolicy();

        int actual = policy.CalculateFee(minutesBefore);

        Assert.Equal(expected, actual);
    }

    [Fact]

    public void Book_PastAppointmentToday_DoesNotCountTowardLimit()
    {
        var scheduler = new Scheduler();

        scheduler.Book(8, 1, 1, 540);
        scheduler.SetNow(1, 720);

        scheduler.Book(8, 1, 3, 480);
        var result = scheduler.Book(8, 2, 3, 500);

        Assert.Equal(BookingResult.Booked, result);
    }
    [Fact]
    public void Cancel_FullWaitingList_GivesSlotToFirstInLine()
    {
        // Arrange
        var scheduler = new Scheduler();

        Appointment appointment =
            scheduler.GetCalendar().FindAt(1, 2, 10 * 60);

        int fee = -1;

        // Act
        var exception = Record.Exception(() =>
        {
            fee = scheduler.Cancel(1, 2, 10 * 60);
        });

        // Assert
        Assert.Null(exception);
        Assert.Equal(0, fee);
        Assert.Equal(2, appointment.GetClientId());
        Assert.Equal(4, appointment.GetWaitingList().GetCount());
    }
    [Fact]
    public void Book_OtherClerkFreeAtSameTime_IsBooked()
    {
        // Arrange
        var scheduler = new Scheduler();

        // Act
        var result = scheduler.Book(8, 2, 2, 9 * 60);

        // Assert
        Assert.Equal(BookingResult.Booked, result);
    }
}
