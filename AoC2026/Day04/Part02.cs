using AoC2026.Interface;
using AoC2026.Uitils;

namespace AoC2026.Day;

internal class Day04Part02 : IDay
{
    string _colours = "roygbv";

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
        string[] barcodes = processor.GetStringArray();
        string newBarcode = "";

        int sum = 0;

        foreach(string barcode in barcodes)
        {
            newBarcode += barcode;
        }

        sum += FindRepetition(newBarcode);

        Console.WriteLine(sum);
    }

    private int FindRepetition(string barcode)
    {
        int barcodeLen = barcode.Length;
        string newBarcode = "";

        for(int i=0; i<barcodeLen; i++)
        {
            newBarcode = barcode[..(i+1)];

            if(CheckBarcode(barcode, newBarcode))
            {
                return i+1;
            }

        }

        Console.WriteLine($"-> No repetition in {barcode}");
        return -1;
    }

    private bool CheckBarcode(string barcode, string newBarcode)
    {
        int idx = 0;
        int newLen = newBarcode.Length;
        int len = barcode.Length;

        while(idx < len)
        {
            for(int i=0; i<newBarcode.Length; i++)
            {
                if(newBarcode[i] == '?')
                {
                    string temp = newBarcode[..i] + barcode[idx];
                    if(i+1 < newLen)
                    {
                        temp = temp + newBarcode[(i+1)..];
                    }

                    newBarcode = temp;
                }
                else if(barcode[idx] != '?' && barcode[idx] != newBarcode[i])
                {
                    return false;
                }

                idx++;
                if(idx == len) return true;
            }
        }

        return true;
    }
}