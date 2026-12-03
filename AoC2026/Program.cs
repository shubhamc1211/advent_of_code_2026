using AoC2026.Interface;
using AoC2026.Uitils;

namespace AoC2026;

internal class Program
{
    static void Main(string[] args)
    {
        string path = "";
        int day = 0;

        int customDay = -1;

        Console.WriteLine("\n\n--- Starting --- \n");

        DaySelector daySelector = new DaySelector(AppContext.BaseDirectory, customDay);
        path = daySelector.GetLatestDayFolderPath();
        day = daySelector.GetLatestDay();

        DayObject dayObject = new DayObject(day);

        IDay dayPart1 = dayObject.GetDayObject(1);
        IDay dayPart2 = dayObject.GetDayObject(2);

        FileReader fileReader = new FileReader();

        if(dayPart2.RunThis())
        {
            Console.WriteLine($"--- Day {day} Part 2 ---");
            string[] lines = fileReader.ReadFile(path, dayPart2.RunTest());
            dayPart2.Solve(lines, new Processor(lines));
        }
        else
        {
            Console.WriteLine($"--- Day {day} Part 1 ---");
            string[] lines = fileReader.ReadFile(path, dayPart1.RunTest());
            dayPart1.Solve(lines, new Processor(lines));
        }
    }
}

