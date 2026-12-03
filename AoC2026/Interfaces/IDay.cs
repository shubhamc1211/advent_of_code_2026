using AoC2026.Uitils;

namespace AoC2026.Interface;

internal interface IDay
{
    public bool RunThis();
    public bool RunTest();
    public void Solve(Processor processor);
}