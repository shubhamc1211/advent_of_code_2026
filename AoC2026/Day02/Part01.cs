using AoC2026.Interface;
using AoC2026.Uitils;

namespace AoC2026.Day;

internal class Day02Part01 : IDay
{
    private Dictionary<char, int> waypointsOrder = new() {
        {'r', 1},
        {'o', 2},
        {'y', 3},
        {'g', 4},
        {'b', 5},
        {'v', 6},
    };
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
        string program = processor.GetString();

        int sum = 0;
        char currentColour = 'r';
        foreach(char nextColour in program)
        {
            sum += NumStepsToNextColour(currentColour, nextColour);
            currentColour = nextColour;
        }

        Console.WriteLine(sum);
    }

    private int NumStepsToNextColour(char currentColour, char nextColour)
    {
        int currentLoc = waypointsOrder[currentColour];
        int targetLoc = waypointsOrder[nextColour];

        if(currentLoc == targetLoc)
        {
            // Console.WriteLine("6");
            return 6;
        }
        else if(currentLoc < targetLoc)
        {
            // Console.WriteLine(targetLoc-currentLoc);
            return targetLoc-currentLoc;
        }
        else
        {
            // Console.WriteLine(6 - (targetLoc-currentLoc));
            return 6 - (currentLoc-targetLoc);
        }
    }
}