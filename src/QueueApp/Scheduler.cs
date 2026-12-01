namespace QueueApp;

public class Scheduler
{
    public const int MaxFutureAppointments = 2;
    public const int MinutesPerDay = 24 * 60;

    private ClientRegistry clients;
    private Calendar calendar;
    private SlotRules rules;
    private CancellationPolicy policy;
    private int nowDay;
    private int nowMinute;

    public Scheduler()
    {
        clients = new ClientRegistry(20);
        calendar = new Calendar(200);
        rules = new SlotRules();
        policy = new CancellationPolicy();
        nowDay = 1;
        nowMinute = 8 * 60;

        string[] names = { "Rivka", "Miriam", "Sara", "Leah", "Chana", "Esther", "Rachel", "Yael" };
        for (int i = 0; i < names.Length; i++)
        {
            clients.AddClient(new Client(i + 1, names[i]));
        }

        calendar.Add(new Appointment(7, 1, 2, 9 * 60));

        Appointment busy = new Appointment(1, 1, 2, 10 * 60);
        for (int id = 2; id <= 6; id++)
        {
            busy.GetWaitingList().Add(id);
        }
        calendar.Add(busy);
    }

    public void SetNow(int day, int minute)
    {
        nowDay = day;
        nowMinute = minute;
    }

    public int GetNowDay()
    {
        return nowDay;
    }

    public int GetNowMinute()
    {
        return nowMinute;
    }

    public ClientRegistry GetClients()
    {
        return clients;
    }

    public Calendar GetCalendar()
    {
        return calendar;
    }

    public int Book(int clientId, int clerk, int day, int minute)
    {
        if (clients.FindById(clientId) == null)
        {
            return BookingResult.UnknownClient;
        }

        if (!rules.IsValidSlot(clerk, minute))
        {
            return BookingResult.InvalidSlot;
        }

        if (day * MinutesPerDay + minute <= nowDay * MinutesPerDay + nowMinute)
        {
            return BookingResult.InvalidSlot;
        }

        if (calendar.CountFutureForClient(clientId, nowDay, nowMinute) >= MaxFutureAppointments)
        {
            return BookingResult.LimitReached;
        }

        Appointment existing = calendar.FindAt(clerk, day, minute);
        if (existing != null)
        {
            if (existing.GetWaitingList().Add(clientId))
            {
                return BookingResult.AddedToWaitingList;
            }
            return BookingResult.WaitingListFull;
        }

        calendar.Add(new Appointment(clientId, clerk, day, minute));
        return BookingResult.Booked;
    }

    public int Cancel(int clerk, int day, int minute)
    {
        Appointment appointment = calendar.FindAt(clerk, day, minute);
        if (appointment == null)
        {
            return -1;
        }

        int minutesBefore = (appointment.GetDay() * MinutesPerDay + appointment.GetMinute())
            - (nowDay * MinutesPerDay + nowMinute);
        int fee = policy.CalculateFee(minutesBefore);
        if (fee == -1)
        {
            return -1;
        }

        WaitingList waiting = appointment.GetWaitingList();
        if (waiting.GetCount() > 0)
        {
            appointment.SetClientId(waiting.Dequeue());
        }
        else
        {
            calendar.Remove(appointment);
        }
        return fee;
    }
    public int FindNextFreeSlot(int clerk, int day, int fromMinute)
    {
        // רצים על כל הדקות ביממה מ־0 ועד סוף היום
        for (int minute = 0; minute < 24 * 60; minute++)
        {
            // 1. בדיקה שהזמן תקין עבור הפקיד
            if (!rules.IsValidSlot(clerk, minute))
            {
                continue;
            }

            // 2. בדיקה שהזמן אינו בעבר ביחס לזמן הנוכחי
            bool isPast = (day * MinutesPerDay + minute) <= (nowDay * MinutesPerDay + nowMinute);
            if (isPast)
            {
                continue;
            }

            // 3. בדיקה שאין כבר תור קבוע אצל הפקיד הזה בזמן הזה
            if (calendar.FindAt(clerk, day, minute) == null)
            {
                return minute; // מצאנו את התור הפנוי הראשון!
            }
        }
        return -1; // אם אין תורים פנויים
    }
}
