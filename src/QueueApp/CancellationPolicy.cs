namespace QueueApp;

public class CancellationPolicy
{
    public const int FreeCancellationMinutes = 24 * 60;
    public const int LateFee = 30;

    public int CalculateFee(int minutesBefore)
    {
        if (minutesBefore >= FreeCancellationMinutes)
        {
            return 0;
        }
        if (minutesBefore >= 0)
        {
            return LateFee;
        }
        return -1;
    }
}
