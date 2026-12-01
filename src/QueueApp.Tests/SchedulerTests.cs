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
        var scheduler = new Scheduler();
        var result = scheduler.Book(8, 1, 3, 15 * 60 + 40);
        Assert.Equal(BookingResult.Booked, result);
    }
    [Fact]
    public void GetTimeText_ShowsHoursAndMinutes()
    {
        var appointment = new Appointment(8, 1, 2, 9 * 60);
        var text = appointment.GetTimeText();
        Assert.Equal("09:00", text);
    }

    [Theory]
    [InlineData(2000, 0)]
    [InlineData(1440, 0)]
    [InlineData(1439, 30)]
    [InlineData(60, 30)]
    [InlineData(0, -1)]
    public void CalculateFee_ReturnsFeeByMinutesBefore(int minutesBefore, int expected)
    {
        var policy = new CancellationPolicy();
        Assert.Equal(expected, policy.CalculateFee(minutesBefore));
    }

    [Fact]
    public void Book_PastAppointmentToday_DoesNotCountTowardLimit()
    {
        var scheduler = new Scheduler();
        scheduler.Book(8, 1, 1, 9 * 60);
        scheduler.SetNow(1, 12 * 60);
        scheduler.Book(8, 1, 3, 8 * 60);
        var result = scheduler.Book(8, 2, 3, 8 * 60 + 20);
        Assert.Equal(BookingResult.Booked, result);
    }

    [Fact]
    public void Cancel_FullWaitingList_GivesSlotToFirstInLine()
    {
        var scheduler = new Scheduler();
        var fee = scheduler.Cancel(1, 2, 10 * 60);
        var appointment = scheduler.GetCalendar().FindAt(1, 2, 10 * 60);
        Assert.Equal(0, fee);
        Assert.Equal(2, appointment.GetClientId());
        Assert.Equal(4, appointment.GetWaitingList().GetCount());
    }

    [Fact]
    public void Book_OtherClerkFreeAtSameTime_IsBooked()
    {
        var scheduler = new Scheduler();
        var result = scheduler.Book(8, 2, 2, 9 * 60);
        Assert.Equal(BookingResult.Booked, result);
    }

    [Fact]
    public void FindNextFreeSlot_SkipsBookedSlots()
    {
        var scheduler = new Scheduler();
        scheduler.Book(8, 1, 3, 8 * 60);
        scheduler.Book(7, 1, 3, 8 * 60 + 20);
        Assert.Equal(8 * 60 + 40, scheduler.FindNextFreeSlot(1, 3));
    }

    [Fact]
    public void FindNextFreeSlot_SkipsPastTimes()
    {
        var scheduler = new Scheduler();
        scheduler.SetNow(3, 10 * 60 + 5);
        Assert.Equal(10 * 60 + 20, scheduler.FindNextFreeSlot(2, 3));
    }
}
