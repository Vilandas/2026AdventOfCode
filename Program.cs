using _2026.Days._01;
using _2026.Days._02;
using _2026.Benchmarks;
using BenchmarkDotNet.Running;

namespace _2026;

public static class Program
{
    public static void Main(string[] _)
    {
        //BenchmarkRunner.Run<Day01Benchmarks>();
        BenchmarkRunner.Run<Day02Benchmarks>();


        // Console.WriteLine($"Day01 P1: {Day01.Part01(Day01.ImportData())}");
        // Console.WriteLine($"Day01 P1: {Day01.Part01_Attempt2(Day01.ImportData())}");
        // Console.WriteLine($"Day01 P2: {Day01.Part02(Day01.ImportData())}");

        //Console.WriteLine($"Day02 P1: {Day02.Part01(Day02.ImportData())}");
        //Console.WriteLine($"Day02 P2: {Day02.Part02(Day02.ImportData())}");
    }
}
