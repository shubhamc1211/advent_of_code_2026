using AoC2026.Interface;
using AoC2026.Uitils;

namespace AoC2026.Day;

internal class Day03Part01 : IDay
{
    char Tree = '#';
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
        char[][] map = processor.Get2DCharArray("");
        int rows = map.Length;
        int cols = map[0].Length;
        int count = 0;

        for(int i=0 ;i<rows;i++)
        {
            for(int j=0;j<cols;j++)
            {
                if(map[i][j] == Tree)
                {
                    count += CountSquares(map, i, j);
                }
            }
        }

        Console.WriteLine(count);
    }

    private int CountSquares(char[][] map, int x, int y)
    {
        int rows = map.Length;
        int cols = map[0].Length;

        int count = 0;

        for(int j = y+1; j < cols; j++)
        {
            if(map[x][j] == Tree)
            {
                if(CheckBottom(map, x, y, j-y))
                {
                    count++;
                }
            }
        }

        return count;
    }

    private bool CheckBottom(char[][] map, int x, int y, int dist)
    {
        int rows = map.Length;
        int cols = map[0].Length;

        if(x+dist >= rows || y+dist >= cols)
        {
            return false;
        }
        else if(map[x+dist][y] != Tree || map[x+dist][y+dist] != Tree)
        {
            return false;
        }

        return true;
    }
}