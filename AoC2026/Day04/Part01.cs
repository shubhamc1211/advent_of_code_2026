using AoC2026.Interface;
using AoC2026.Uitils;

namespace AoC2026.Day;

internal class Day04Part01 : IDay
{
    string _colours = "roygbv";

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
        string[] barcodes = processor.GetStringArray();
        int sum = 0;

        foreach(string barcode in barcodes)
        {
            sum += FindRepetition(barcode);
        }

        Console.WriteLine(sum);
    }

    private int FindRepetition(string barcode)
    {
        int barcodeLen = barcode.Length;
        string newBarcode = "";
        List<string> instructions = new List<string>();

        for(int i=0; i<barcodeLen; i++)
        {
            instructions = FindInstructions(barcode[..(i+1)]);

            foreach(string instruction in instructions)
            {
                newBarcode = CreateNewBarcode(instruction, barcodeLen);
                if(CompareStrings(barcode, newBarcode))
                {
                    return i+1;
                }
            }
        }

        Console.WriteLine($"-> No repetition in {barcode}");
        return -1;
    }

    private List<string> FindInstructions(string instruction)
    {
        List<string> instructions = new List<string>();

        FindAllInstructions(instructions, instruction, "", 0);

        return instructions;
    }

    private void FindAllInstructions(List<string> instructions, string instruction, string correctInstruction, int idx)
    {
        if(correctInstruction.Length == instruction.Length)
        {
            instructions.Add(correctInstruction);
            return;
        }

        if(instruction[idx] != '?')
        {
            FindAllInstructions(instructions, instruction, correctInstruction+instruction[idx], idx+1);
        } 
        else
        {
            foreach(char color in _colours)
            {
                FindAllInstructions(instructions, instruction, correctInstruction+color, idx+1);
            }
        }
    }

    private string CreateNewBarcode(string instruction, int len)
    {
        string newBarcode = "";

        while(newBarcode.Length < len)
        {
            newBarcode += instruction;
        }

        return newBarcode[..len];
    }

    private bool CompareStrings(string s1, string s2)
    {
        for(int i=0; i<s1.Length; i++)
        {
            if(s1[i] == '?' || s2[i] == '?') continue;
            if(s1[i] != s2[i])
            {
                return false;
            }
        }

        return true;
    }
}