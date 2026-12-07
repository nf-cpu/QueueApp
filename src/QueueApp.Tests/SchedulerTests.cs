using System.Globalization;
using System.Net.WebSockets;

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
        var result = rules.IsValidSlot(1, 940);
        Assert.True(result);
    }
    [Theory]
    //[InlineData(10 * 60,"10:00")]
    [InlineData(9 * 60, "09:00")]
    public void GetTimeText_ShowsHoursAndMinutes(int minute,string expected)
    {
        Appointment a=new Appointment(1, 1, 2, minute);
         var result =a.GetTimeText();
        Assert.Equal(expected,result);
    }
    [Theory]
    [InlineData(2000,0)]
    [InlineData(1440, 0)]
    [InlineData(1439, 30)]
    [InlineData(60, 30)]
    [InlineData(0, -1)]
    public void CalculateFee_Edges(int minute, int expected)
    {
        CancellationPolicy c=new CancellationPolicy();
        var result = c.CalculateFee(minute);
        Assert.Equal(expected, result);
    }
    [Fact]
    public void Book_PastAppointmentToday_DoesNotCountTowardLimit()
    {
        Calendar calendar = new Calendar(200);
        calendar.Add(new Appointment(8, 1, 1, 9*60));
        calendar.Add(new Appointment(8, 1, 3, 8*60));
        var result= calendar.CountFutureForClient(8,1,12*60);
        //calendar.Add(new Appointment(8, 2, 3, 8*60+20));
        Assert.Equal(1, result);
    }
    //5
    //[Fact]
    //public void Cancel_FullWaitingList_GivesSlotToFirstInLine()
    //{
    //    Scheduler scheduler = new Scheduler();
    //    Appointment busy = new Appointment(1, 1, 2, 10 * 60);   //WaitingList w=new WaitingList();
    //    scheduler.Cancel(1, 2, 10*60);
    //    var result = busy.GetWaitingList().Dequeue();//לא עובד
    //    Assert.Equal(2, result);
    //    Assert.Equal(4, busy.GetWaitingList().GetCount());
    //}
    //6
    [Fact]
    public void Book_OtherClerkFreeAtSameTime_IsBooked()
    {
        Scheduler scheduler = new Scheduler();
        var result =scheduler.Book(8, 2,2, 9*60);
        Assert.Equal(1,result);
    }
}
    
