namespace QueueApp;

public class Appointment
{
    private int clientId;
    private int clerk;
    private int day;
    private int minute;
    private WaitingList waitingList;

    public Appointment(int clientId, int clerk, int day, int minute)
    {
        this.clientId = clientId;
        this.clerk = clerk;
        this.day = day;
        this.minute = minute;
        this.waitingList = new WaitingList();
    }

    public int GetClientId()
    {
        return clientId;
    }

    public void SetClientId(int clientId)
    {
        this.clientId = clientId;
    }

    public int GetClerk()
    {
        return clerk;
    }

    public int GetDay()
    {
        return day;
    }

    public int GetMinute()
    {
        return minute;
    }

    public WaitingList GetWaitingList()
    {
        return waitingList;
    }

    public string GetTimeText()
    {
        int hours = minute / 60;
        int minutes = minute - (hours*60);
        return hours.ToString("00") + ":" + minutes.ToString("00");
    }
}
