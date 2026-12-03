using System.IO;

namespace AoC2026.Uitils;

internal class FileReader()
{
    private string _path = "";

    public string[] ReadFile(string path = "", bool isTest = true)
    {
        if(path != "")
        {
            _path = path;
        }

        string ext = isTest ? "sample.txt" : "input.txt";
        _path = Path.Combine(_path, ext);

        return File.ReadAllLines(_path);
    }
}