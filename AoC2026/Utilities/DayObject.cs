using AoC2026.Day;
using AoC2026.Interface;

namespace AoC2026.Uitils;

internal class DayObject(int day = 0)
{
     private readonly int _day = day;

    public IDay GetDayObject(int part = 0)
    {
        switch (_day)
        {
            // case 1:
            // {
            //     return part == 1 ? new Day01Part01() : new Day01Part02();
            // }
            // case 2:
            // {
            //     return part == 1 ? new Day02Part01() : new Day02Part02();
            // }
            // case 3:
            // {
            //     return part == 1 ? new Day03Part01() : new Day03Part02();
            // }
            // case 4:
            // {
            //     return part == 1 ? new Day04Part01() : new Day04Part02();
            // }
            // case 5:
            // {
            //     return part == 1 ? new Day05Part01() : new Day05Part02();
            // }
            // case 6:
            // {
            //     return part == 1 ? new Day06Part01() : new Day06Part02();
            // }
            // case 7:
            // {
            //     return part == 1 ? new Day07Part01() : new Day07Part02();
            // }
            // case 8:
            // {
            //     return part == 1 ? new Day08Part01() : new Day08Part02();
            // }
            // case 9:
            // {
            //     return part == 1 ? new Day09Part01() : new Day09Part02();
            // }
            // case 10:
            // {
            //     return part == 1 ? new Day10Part01() : new Day10Part02();
            // }
            // case 11:
            // {
            //     return part == 1 ? new Day11Part01() : new Day11Part02();
            // }
            // case 12:
            // {
            //     return part == 1 ? new Day12Part01() : new Day12Part02();
            // }
            default:
            {
                return part == 1 ? new Day00Part01() : new Day00Part02();
            }
        }
    }
}