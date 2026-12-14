using System.Runtime.ConstrainedExecution;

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
        var isValidSlot = new SlotRules();
        bool result = isValidSlot.IsValidSlot(1, 940);
        Assert.Equal(true, result);
    }
    [Fact]
    public void GetTimeText_ShowsHoursAndMinutes()
    {
        var appointmentTime = new Appointment(234,1,2,540);
        string result = appointmentTime.GetTimeText();
        Assert.Equal("09:00", result);
    }
    [Theory]
    [InlineData(2000, 0)]
    [InlineData(1440,0)]
    [InlineData(1439, 30)]
    [InlineData(60, 30)]
    [InlineData(0, -1)]
    public void CalculateFee_RightCalculationOfLateTime(int minutesBefore,int expected)
    {
        CancellationPolicy cancellationPolicy = new CancellationPolicy();

        var result = cancellationPolicy.CalculateFee(minutesBefore);

        Assert.Equal(expected, result);
    }
    [Fact]
    public void Book_PastAppointmentToday_DoesNotCountTowardLimit()
    {
        Scheduler scheduler = new Scheduler();
        Calendar calendar = new Calendar(90);

        calendar.Add(new Appointment(8, 1,1,9 * 60));
        //scheduler.SetNow(2, 12 * 60);
        calendar.Add(new Appointment(8, 1, 3, 8 * 60));
    
        int result = calendar.CountFutureForClient(8, 1, 12 * 60);
        Assert.Equal(1, result);
    }
    [Fact]
    public void Cancel_FullWaitingList_GivesSlotToFirstInLine()
    {
        Scheduler scheduler = new Scheduler();

        int result = scheduler.Cancel(1, 2, 10*60);
     
        Assert.Equal(0, result);
    }
    [Fact]
    public void Book_OtherClerkFreeAtSameTime_IsBooked()
    {
        Scheduler scheduler = new Scheduler();
        int result = scheduler.Book(8, 2, 2, 9*60);
        

        Assert.Equal(BookingResult.Booked, result);
    }
    
}
