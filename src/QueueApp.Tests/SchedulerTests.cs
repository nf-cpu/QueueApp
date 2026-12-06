using System.Collections.Generic;
using System.Security;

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
        var rules= new SlotRules();
        var result = rules.IsValidSlot(1, 940);
        Assert.True(result);
    }
    [Fact]
    public void GetTimeText_ShowsHoursAndMinutes()
    {
        Appointment appointment = new Appointment( 1,  1,  2,  540);
        string actual = appointment.GetTimeText();
        Assert.Equal("09:00", actual);
    }
    [Theory]
    [InlineData(2000, 0)]
    [InlineData(1440, 0)]
    [InlineData(1439, 30)]
    [InlineData(60, 30)]
    [InlineData(0, -1)]
    public void CalculateFee_ReturnsExpectedFeeByMinutesBefore(int minutesBefore, int expectedFee)
    {
        var c = new CancellationPolicy();
       var actualFee= c.CalculateFee(minutesBefore);
        Assert.Equal(expectedFee, actualFee);

}
    [Fact]
    public void Book_PastAppointmentToday_DoesNotCountTowardLimit()
    {
        var c = new Calendar(5);
        c.Add(new Appointment( 8,  1, 1,  600));
        c.Add(new Appointment(8,  1,  1, 800));
        var result = c.CountFutureForClient(8, 1, 720);
        Assert.Equal(1, result);
    }
    [Fact]

    public void Cancel_FullWaitingList_GivesSlotToFirstInline()
    {
        var scheduler = new Scheduler();
        var result = scheduler.Cancel(1, 2, 600);
        var appt = scheduler.GetCalendar().FindAt(1, 2, 600);
        Assert.Equal(0, result);
        Assert.Equal(2, appt.GetClientId());
        Assert.Equal(4, appt.GetWaitingList().GetCount());
    }
    [Fact]

    public void Book_OtherClerkFreeAtSameTime_IsBooked()
    {
        var s = new Scheduler();
        var result = s.Book(8, 2, 2, 540);
        Assert.Equal( BookingResult.Booked,result);
    }
    [Fact]

    public void FindNextFreeSlot_ReturnsEarliestAvailable()
    {
        var s = new Scheduler();
        s.Book(8, 1, 3, 480);
        s.Book(7, 1, 3,500);
        var result = s.FindNextFreeSlot(1, 3,0);
        Assert.Equal(520, result);
    }
    [Fact]
    public void FindNextFreeSlot_AfterCurrentTime_ReturnsNextSlot()
    {
        var s = new Scheduler();
        s.SetNow(3, 605);
        var result = s.FindNextFreeSlot(2, 3,605);
        Assert.Equal(620, result);
    }
}

