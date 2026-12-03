using AoC2026.Interface;
using AoC2026.Uitils;

namespace AoC2026.Day;

internal class Day01Part02 : IDay
{
    public bool RunThis()
    {
        // return false;
        return true;
    }
    public bool RunTest()
    {
        // return true;
        return false;
    }
    public void Solve(Processor processor)
    {
        // Console.WriteLine("\n-- Part 1 not Implemented");
        int[] ids = processor.Get1DIntArray();

        Dictionary<int,int> counter = GetCounts(ids);

        int min1 = int.MaxValue;
        int min2 = int.MaxValue;
        int min3 = int.MaxValue;

        int minId1 = 0;
        int minId2 = 0;
        int minId3 = 0;

        foreach(int id in counter.Keys)
        {
            if(counter[id] <= min1)
            {
                min3 = min2;
                min2 = min1;
                min1 = counter[id];

                minId3 = minId2;
                minId2 = minId1;
                minId1 = id;
            } else if(counter[id] <= min2)
            {
                min3 = min2;
                min2 = counter[id];

                minId3 = minId2;
                minId2 = id;
            }
            else if(counter[id] < min3)
            {
                min3 = counter[id];

                minId3 = id;
            }
        }

        Console.WriteLine(minId1 * minId2 * minId3);
    }

    private Dictionary<int, int> GetCounts(int[] ids)
    {
        Dictionary<int, int> counter = new Dictionary<int, int>();

        foreach(int id in ids)
        {
            if(counter.ContainsKey(id))
            {
                counter[id]++;
            } else
            {
                counter[id] = 1;
            }
        }

        return counter;
    }
}