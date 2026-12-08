using AoC2026.Interface;
using AoC2026.Uitils;

namespace AoC2026.Day;

internal class Day03Part02 : IDay
{
    char Tree = '#';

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
        // Console.WriteLine("\n-- Part 2 not Implemented");
        char[][] map = processor.Get2DCharArray("");
        
        int rows = map.Length;
        int cols = map[0].Length;
        int count = 0;

        for(int i=0; i<rows; i++)
        {
            for(int j=0; j<cols; j++)
            {
                if(map[i][j] == Tree)
                {
                    count += CountSquaresForOnePoint(map, i, j);
                    map[i][j] = '.';
                }
            }
        }

        Console.WriteLine(count);
    }

    private int CountSquaresForOnePoint(char[][] originalMap, int x, int y)
    {
        int rows = originalMap.Length;
        int cols = originalMap[0].Length;

        char[][] map = originalMap.Select(row => row.ToArray()).ToArray();

        int count = 0;

        for(int i = 0; i<rows; i++)
        {
            for(int j = 0; j<cols; j++)
            {
                if((i!=x || j!=y) && map[i][j] == Tree)
                {
                    count += CountSquaresForTwoPoint(map, x, y, i, j);
                }
            }
        }

        return count;
    }

    private int CountSquaresForTwoPoint(char[][] map, int x1, int y1, int x2, int y2)
    {
        int rows = map.Length;
        int cols = map[0].Length;

        int count = 0;

        double lenTop = FindLength(x1, y1, x2, y2);

        // Left Bottom
        for(int i=x1+1; i<rows; i++)
        {
            for(int j=0; j<y2; j++)
            {
                if(map[i][j] != Tree) continue;
                if(x1 == i && y1 == j) continue;
                if(x2 == i && y2 == j) continue;

                if(FindLength(x1, y1, i, j) == lenTop)
                {
                    count += CountSquaresForThreePoint(map, x1, y1, x2, y2, i, j);
                }
            }
        }

        return count;
    }

    private int CountSquaresForThreePoint(char[][] map, int x1, int y1, int x2, int y2, int x3, int y3)
    {
        int rows = map.Length;
        int cols = map[0].Length;

        int count = 0;

        double lenTop = FindLength(x1, y1, x2, y2);

        // Right Bottom
        for(int i=x2+1; i<rows; i++)
        {
            for(int j=0; j<cols; j++)
            {
                if(map[i][j] != Tree) continue;
                if(x1 == i && y1 == j) continue;
                if(x2 == i && y2 == j) continue;
                if(x3 == i && y3 == j) continue;

                if(FindLength(i, j, x2, y2) == lenTop && FindLength(i, j, x3, y3) == lenTop)
                {
                    if(CheckSquare(x1, y1, x2, y2, x3, y3, i, j))
                    {
                        count++;
                    }
                }
            }
        }

        return count;
    }

    private double FindLength(int x1, int y1, int x2, int y2)
    {
        double diffX = x2 - x1;
        double diffY = y2 - y1;

        double diffXSq = diffX * diffX;
        double diffYSq = diffY * diffY;

        return Math.Sqrt(diffXSq + diffYSq);
    }

    private bool CheckSquare(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4)
    {
        int a = x2-x1;
        int b = y2-y1;
        int c = x3-x1;
        int d = y3-y1;

        return (a*c) + (b*d) == 0;
    }
}