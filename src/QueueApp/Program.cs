namespace QueueApp;

public class Program
{
    public static void Main(string[] args)
    {
        Scheduler scheduler = new Scheduler();
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("=== Appointments ===   Now: day " + scheduler.GetNowDay() + " " + FormatTime(scheduler.GetNowMinute()));
            Console.WriteLine("1. Set current time");
            Console.WriteLine("2. Show a day");
            Console.WriteLine("3. Book an appointment");
            Console.WriteLine("4. Cancel an appointment");
            Console.WriteLine("5. Show clients");
            Console.WriteLine("6. Next free appointment");
            Console.WriteLine("0. Exit");
            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                int day = ReadNumber("Day: ");
                int minute = ReadTime("Time (HH:MM): ");
                scheduler.SetNow(day, minute);
            }
            else if (choice == "2")
            {
                ShowDay(scheduler, ReadNumber("Day: "));
            }
            else if (choice == "3")
            {
                int clientId = ReadNumber("Client id: ");
                int clerk = ReadNumber("Clerk (1-2): ");
                int day = ReadNumber("Day: ");
                int minute = ReadTime("Time (HH:MM): ");
                int result = scheduler.Book(clientId, clerk, day, minute);
                Console.WriteLine(DescribeResult(result));
            }
            else if (choice == "4")
            {
                int clerk = ReadNumber("Clerk (1-2): ");
                int day = ReadNumber("Day: ");
                int minute = ReadTime("Time (HH:MM): ");
                int fee = scheduler.Cancel(clerk, day, minute);
                if (fee == -1)
                {
                    Console.WriteLine("Cannot cancel this appointment.");
                }
                else
                {
                    Console.WriteLine("Cancelled. Fee: " + fee + " NIS.");
                }
            }
            else if (choice == "5")
            {
                ClientRegistry clients = scheduler.GetClients();
                for (int i = 0; i < clients.GetCount(); i++)
                {
                    Client client = clients.GetClientAt(i);
                    Console.WriteLine(client.GetId() + "  " + client.GetName());
                }
            }
            else if (choice == "6")
            {
                Console.Write("Clerk (1 or 2): ");
                int clerk = int.Parse(Console.ReadLine());
                Console.Write("Day: ");
                int day = int.Parse(Console.ReadLine());

                int nextMinute = scheduler.FindNextFreeSlot(clerk, day);
                if (nextMinute == -1)
                {
                    Console.WriteLine("No free appointments on this day.");
                }
                else
                {
                    int hours = nextMinute / 60;
                    int minutes = nextMinute % 60;
                    Console.WriteLine("Next free: " + hours.ToString("00") + ":" + minutes.ToString("00"));
                }
            }

            else if (choice == "0")
            {
                running = false;
            }
        }
    }

    private static void ShowDay(Scheduler scheduler, int day)
    {
        Calendar calendar = scheduler.GetCalendar();
        bool any = false;
        for (int i = 0; i < calendar.GetCount(); i++)
        {
            Appointment a = calendar.GetAt(i);
            if (a.GetDay() == day)
            {
                Client client = scheduler.GetClients().FindById(a.GetClientId());
                Console.WriteLine("Clerk " + a.GetClerk() + "  " + a.GetTimeText() + "  " + client.GetName()
                    + "  (waiting: " + a.GetWaitingList().GetCount() + ")");
                any = true;
            }
        }
        if (!any)
        {
            Console.WriteLine("No appointments on this day.");
        }
    }

    private static string DescribeResult(int result)
    {
        if (result == BookingResult.Booked)
        {
            return "Booked.";
        }
        if (result == BookingResult.AddedToWaitingList)
        {
            return "This slot is taken. You were added to the waiting list.";
        }
        if (result == BookingResult.InvalidSlot)
        {
            return "This time cannot be booked.";
        }
        if (result == BookingResult.LimitReached)
        {
            return "This client already has the maximum number of future appointments.";
        }
        if (result == BookingResult.WaitingListFull)
        {
            return "This slot is taken and its waiting list is full.";
        }
        return "Unknown client.";
    }

    private static string FormatTime(int minute)
    {
        return (minute / 60).ToString("00") + ":" + (minute % 60).ToString("00");
    }

    private static int ReadNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value))
            {
                return value;
            }
            Console.WriteLine("Please enter a number.");
        }
    }

    private static int ReadTime(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string[] parts = (Console.ReadLine() ?? "").Split(':');
            if (parts.Length == 2 && int.TryParse(parts[0], out int h) && int.TryParse(parts[1], out int m)
                && h >= 0 && h < 24 && m >= 0 && m < 60)
            {
                return h * 60 + m;
            }
            Console.WriteLine("Please enter a time like 08:20.");
        }
    }
}
