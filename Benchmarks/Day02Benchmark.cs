using _2026.Days._02;
using BenchmarkDotNet.Attributes;

namespace _2026.Benchmarks;

[MemoryDiagnoser]
public class Day02Benchmarks
{
    private string _data = "";

    [GlobalSetup]
    public void Setup()
    {
        _data = Day02.ImportData();
    }

    [Benchmark]
    public int Part01()
    {
        return Day02.Part01(_data);
    }

    [Benchmark]
    public int Part02()
    {
        return Day02.Part02(_data);
    }
}