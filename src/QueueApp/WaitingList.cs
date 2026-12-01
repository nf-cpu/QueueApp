namespace QueueApp;

public class WaitingList
{
    public const int Capacity = 5;

    private int[] clientIds;
    private int count;

    public WaitingList()
    {
        clientIds = new int[Capacity];
        count = 0;
    }

    public int GetCount()
    {
        return count;
    }

    public bool Add(int clientId)
    {
        if (count == Capacity)
        {
            return false;
        }
        clientIds[count] = clientId;
        count++;
        return true;
    }

    public int Dequeue()
    {
        int first = clientIds[0];
        for (int i = 0; i < count-1; i++)
        {
            clientIds[i] = clientIds[i + 1];
        }
        count--;
        return first;
    }
}
