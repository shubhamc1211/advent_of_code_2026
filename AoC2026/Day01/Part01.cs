using System.Data.Common;
using AoC2026.Interface;
using AoC2026.Uitils;

namespace AoC2026.Day;

internal class Day01Part01 : IDay
{
    public bool RunThis()
    {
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

        int max1 = 0;
        int max2 = 0;
        int max3 = 0;

        int maxId1 = 0;
        int maxId2 = 0;
        int maxId3 = 0;

        foreach(int id in counter.Keys)
        {
            if(counter[id] >= max1)
            {
                max3 = max2;
                max2 = max1;
                max1 = counter[id];

                maxId3 = maxId2;
                maxId2 = maxId1;
                maxId1 = id;
            } else if(counter[id] >= max2)
            {
                max3 = max2;
                max2 = counter[id];

                maxId3 = maxId2;
                maxId2 = id;
            }
            else if(counter[id] > max3)
            {
                max3 = counter[id];

                maxId3 = id;
            }
        }

        Console.WriteLine(maxId1 * maxId2 * maxId3);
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