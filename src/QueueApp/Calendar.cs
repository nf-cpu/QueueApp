namespace QueueApp;

public class Calendar
{
    private Appointment[] appointments;
    private int count;

    public Calendar(int capacity)
    {
        appointments = new Appointment[capacity];
        count = 0;
    }

    public void Add(Appointment appointment)
    {
        appointments[count] = appointment;
        count++;
    }

    public void Remove(Appointment appointment)
    {
        for (int i = 0; i < count; i++)
        {
            if (appointments[i] == appointment)
            {
                for (int j = i; j < count - 1; j++)
                {
                    appointments[j] = appointments[j + 1];
                }
                appointments[count - 1] = null;
                count--;
                return;
            }
        }
    }

    public int GetCount()
    {
        return count;
    }

    public Appointment GetAt(int index)
    {
        return appointments[index];
    }

    public Appointment FindAt(int clerk, int day, int minute)
    {
        for (int i = 0; i < count; i++)
        {
            Appointment a = appointments[i];
            if (a.GetClerk() == clerk && a.GetDay() == day && a.GetMinute() == minute)
            {
                return a;
            }
        }
        return null;
    }

    public int CountFutureForClient(int clientId, int nowDay, int nowMinute)
    {
        int result = 0;
        for (int i = 0; i < count; i++)
        {
            Appointment a = appointments[i];

            // המרת הזמן של הפגישה והזמן הנוכחי לדקות כלליות (יום כפול 1440 דקות + דקות ביום)
            int appointmentTotalMinutes = a.GetDay() * 1440 + a.GetMinute();
            int nowTotalMinutes = nowDay * 1440 + nowMinute;

            if (a.GetClientId() == clientId && appointmentTotalMinutes > nowTotalMinutes)
            {
                result++;
            }
        }
        return result;
    }
}
