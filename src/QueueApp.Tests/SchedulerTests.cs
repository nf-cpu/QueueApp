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
        var scheduler =new Scheduler();
        var result=scheduler.Book(clientId: 8, clerk: 1, day: 3, minute: 940);
        Assert.Equal(BookingResult.Booked, result);
    }
    [Fact]
    public void GetTimeText_ShowsHoursAndMinutes()
    {

        var appointment = new Appointment(clientId: 1, clerk: 1, day: 2, minute: 500);

        Assert.Equal("08:20", appointment.GetTimeText());
    }
    [Theory]
    [InlineData(2000, 0)]
    [InlineData(1440, 0)]
    [InlineData(1439, 30)]
    [InlineData(60, 30)]
    [InlineData(0, -1)]
    public void CalculateFee_ReturnsExpectedFeeAtBoundaries(int minutesBefore, int expectedFee)
    {
        var policy = new CancellationPolicy(); // ודאי שזה שם המחלקה של policy

        int actualFee = policy.CalculateFee(minutesBefore);

        Assert.Equal(expectedFee, actualFee);
    }
    [Fact]
    public void Book_PastAppointmentToday_DoesNotCountTowardLimit()
    {
        var scheduler = new Scheduler();
        scheduler.Book(clientId: 8, clerk: 1, day: 1, minute: 9 * 60);
        scheduler.SetNow(day: 1, minute: 12 * 60); 
        scheduler.Book(clientId: 8, clerk: 1, day: 3, minute: 8 * 60);
        var result = scheduler.Book(clientId: 8, clerk: 2, day: 3, minute: 8 * 60 + 20);
        Assert.Equal(BookingResult.Booked, result);
    }
    [Fact]
    public void Cancel_FullWaitingList_GivesSlotToFirstInLine()
    {
        var scheduler = new Scheduler();
        int clerk = 1, day = 3, minute = 10 * 60;
        scheduler.Book(clientId: 1, clerk, day, minute);
        for (int clientId = 2; clientId <= 6; clientId++)
        {
            scheduler.Book(clientId, clerk, day, minute);
        }
        int fee = scheduler.Cancel(clerk, day, minute);
        var appointment = scheduler.GetCalendar().FindAt(clerk, day, minute);
        Assert.Equal(0, fee);
        Assert.Equal(2, appointment.GetClientId()); 
        Assert.Equal(4, appointment.GetWaitingList().GetCount()); 
    }
    [Fact]
    public void Book_OtherClerkFreeAtSameTime_IsBooked()
    {
        var scheduler = new Scheduler();
        scheduler.Book(clientId: 1, clerk: 1, day: 3, minute: 9 * 60);
        var result = scheduler.Book(clientId: 8, clerk: 2, day: 3, minute: 9 * 60);
        Assert.Equal(BookingResult.Booked, result);
    }
    [Fact]
    public void FindNextFreeSlot_SkipsBookedSlots_ReturnsEarliestFree()
    {
        var scheduler = new Scheduler();
        scheduler.Book(clientId: 8, clerk: 1, day: 3, minute: 8 * 60);
        scheduler.Book(clientId: 7, clerk: 1, day: 3, minute: 8 * 60 + 20);
        int nextSlot = scheduler.FindNextFreeSlot(clerk: 1, day: 3);
        Assert.Equal(8 * 60 + 40, nextSlot);
    }

    [Fact]
    public void FindNextFreeSlot_SkipsPassedTimes_ReturnsNextAvailable()
    {
        var scheduler = new Scheduler();
        scheduler.SetNow(day: 3, minute: 10 * 60 + 5); 
        int nextSlot = scheduler.FindNextFreeSlot(clerk: 2, day: 3);
        Assert.Equal(10 * 60 + 20, nextSlot);
    }




}
