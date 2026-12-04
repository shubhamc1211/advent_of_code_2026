using AoC2026.Interface;
using AoC2026.Uitils;

namespace AoC2026.Day;

internal class Day02Part02 : IDay
{
    private Dictionary<char, int> waypointsOrder = new() {
        {'r', 1},
        {'o', 2},
        {'y', 3},
        {'g', 4},
        {'b', 5},
        {'v', 6},
    };
    private string order = "rvbgyo";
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
        // Console.WriteLine("\n-- Part 2 not Implemented --");
        string program = processor.GetString();
        string newPrgram = CreateNewProgram(program);

        int sum = 0;
        char currentColour = 'r';
        foreach(char nextColour in newPrgram)
        {
            sum += NumStepsToNextColour(currentColour, nextColour);
            currentColour = nextColour;
        }

        Console.WriteLine(sum);
    }

    private string CreateNewProgram(string program)
    {
        string newProgram = "";
        Dictionary<char, int> counts = colourCounter(program);

        foreach(char colour in order)
        {
            if(!counts.ContainsKey(colour)) continue;
            // Console.WriteLine(counts[colour]);
            for(int i = 0; i < counts[colour]; i++)
            {
                newProgram += colour;
            }
        }

        // Console.WriteLine(newProgram);
        return newProgram;
    }

    private Dictionary<char, int> colourCounter(string program)
    {
        Dictionary<char, int> counts = new Dictionary<char, int>();

        foreach(char colour in program)
        {
            if(counts.ContainsKey(colour))
            {
                counts[colour]++;
            }
            else
            {
                counts[colour] = 1;
            }
        }

        return counts;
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