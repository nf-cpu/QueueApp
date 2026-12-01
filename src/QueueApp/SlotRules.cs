namespace QueueApp;

public class SlotRules
{
    public const int OpenTime = 8 * 60;
    public const int CloseTime = 16 * 60;
    public const int SlotLength = 20;
    public const int Clerks = 2;

    public bool IsValidSlot(int clerk, int minute)
    {
        if (clerk < 1 || clerk > Clerks)
        {
            return false;
        }
        if (minute < OpenTime)
        {
            return false;
        }
        if (minute % SlotLength != 0)
        {
            return false;
        }
        return minute + SlotLength <= CloseTime;
    }
}
