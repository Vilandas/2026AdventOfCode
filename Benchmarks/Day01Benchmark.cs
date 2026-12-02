using _2026.Days._01;
using BenchmarkDotNet.Attributes;

namespace _2026.Benchmarks;

[MemoryDiagnoser]
public class Day01Benchmarks
{
    private int[] _data = [];

    [GlobalSetup]
    public void Setup()
    {
        _data = Day01.ImportData();
    }

    // [Benchmark]
    // public int Part01()
    // {
    //     return Day01.Part01(_data);
    // }

    [Benchmark]
    public int Part01_Attempt2()
    {
        return Day01.Part01_Attempt2(_data);
    }


    [Benchmark]
    public int Part02()
    {
        return Day01.Part02(_data);
    }
}