using System.IO;

namespace AoC2026.Uitils;

internal class DaySelector(string rootPath = ".", int customDay = -1)
{
    private readonly string _rootPath = Path.GetFullPath(Path.Combine(rootPath, "..", "..", ".."));
    private readonly int _customDay = customDay;
    private string _dayFolderPath = "";
    private string _dayFolderName = "";
    private int _numDay = 0;

    public string GetLatestDayFolderPath()
    {
        string[] folders = Directory.GetDirectories(_rootPath, "Day*");

        if(_customDay == -1 || _customDay >= folders.Length)
        {
            return folders[folders.Length-1];
        }

        return folders[_customDay];
    }

    public string GetLatestDayFolder()
    {
        if(_dayFolderPath == "")
        {
            _dayFolderPath = GetLatestDayFolderPath();
        }

        string[] partOfPath = _dayFolderPath.Split("\\");
        _dayFolderName = partOfPath[partOfPath.Length-1];

        return _dayFolderName;
    }

    public int GetLatestDay()
    {
        if(_dayFolderName == "")
        {
            _dayFolderName = GetLatestDayFolder();
        }

        _numDay = int.Parse(_dayFolderName[3..5]);

        return _numDay;
    }

}