namespace AoC2026.Uitils;

internal class Processor(string[] lines)
{
    private string[] _lines = lines;

    public string GetString()
    {
        return _lines[0];
    }

    public string[] GetStringArray()
    {
        return _lines;
    }

    public string[][] Get2DStringArray(string sep = " ")
    {
        string[][] input = new string[_lines.Length][];

        for(int i = 0; i < _lines.Length; i++)
        {
            input[i] = _lines[i].Split(sep);
        }

        return input;
    }

    public char[][] Get2DCharArray()
    {
        char[][] input = new char[_lines.Length][];

        for(int i = 0; i < _lines.Length; i++)
        {
            input[i] = _lines[i].ToCharArray();
        }

        return input;
    }

    public int[] Get1DIntArray()
    {
        int[] input = new int[_lines.Length];

        for(int i = 0; i < _lines.Length; i++)
        {
            input[i] = int.Parse(_lines[i]);
        }

        return input;
    }
}