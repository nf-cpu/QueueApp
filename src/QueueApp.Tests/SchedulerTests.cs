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
        var rules = new SlotRules();
        int clerk = 1;
        int minute = 15 * 60 + 40;
        bool result = rules.IsValidSlot(clerk, minute);
        Assert.True(result);
    }
    [Fact]
    public void GetTimeText_ShowsHoursAndMinutes()
    {
        var appointment = new Appointment(clientId: 1, clerk: 1, day: 2, minute: 540);
        string result = appointment.GetTimeText();
        Assert.Equal("09:00", result);
    }
    [Theory]
    [InlineData(2000, 0)]
    [InlineData(1440, 0)]
    [InlineData(1439, 30)]
    [InlineData(60, 30)]
    [InlineData(0, -1)]
    public void CalculateFee_TestCases(int minutesBefore, int expectedFee)
    {
        var policy = new CancellationPolicy();

        int actualFee = policy.CalculateFee(minutesBefore);

        Assert.Equal(expectedFee, actualFee);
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
    public void Cancel_FullWaitingList_GivesSlotToFirstInline()
    {
        var scheduler = new Scheduler();

        scheduler.Book(1, 1, 2, 600);

        scheduler.Book(2, 1, 2, 600);
        scheduler.Book(3, 1, 2, 600);
        scheduler.Book(4, 1, 2, 600);
        scheduler.Book(5, 1, 2, 600);
        var result = scheduler.Cancel(1, 2, 600);
        Assert.Equal(0, result);
    }
    [Fact]
    public void Book_OtherClerkFreeAtSameTime_IsBooked()
    {
        var scheduler = new Scheduler();
        scheduler.Book(1, 1, 2, 540);
        var result = scheduler.Book(8, 2, 2, 540);
        Assert.Equal(BookingResult.Booked, result);
    }
    [Fact]
    public void FindNextFreeSlot_ReturnsEarliestAvailable()
    {
        var scheduler = new Scheduler();
        scheduler.Book(8, 1, 3, 480); 
        scheduler.Book(7, 1, 3, 500);

        int nextSlot = scheduler.FindNextFreeSlot(1, 3, 0);
        Assert.Equal(520, nextSlot);
    }

    [Fact]
    public void FindNextFreeSlot_ConsidersCurrentTime()
    {
        var scheduler = new Scheduler();
        scheduler.SetNow(3, 605);

        int nextSlot = scheduler.FindNextFreeSlot(2, 3, 605);
        Assert.Equal(620, nextSlot);
    }
}
