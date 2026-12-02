namespace _2026.Days._02;

public static class Day02
{
    private static int[] _map = [];

    public static string ImportData()
    {
        return File.ReadAllText("/mnt/VolD/github/2026AdventOfCode/Days/02/input.txt");
    }

    public static int Part01(string data)
    {
        InitMap();
        int currentWaypoint = MapCharToInt('r');
        int total = 0;

        foreach (char nextChar in data)
        {
            int nextWaypoint = MapCharToInt(nextChar);
            // R > O 2 - 1 = 1   YES
            // V > R 1 - 6 = -5 (+6) = 1 YES  
            // Y > O 2 - 3 = -1 (+6) = 5 YES
            // R > R 1 - 1 = 0 (+6) = 6 YES

            int nextLength = nextWaypoint - currentWaypoint;
            currentWaypoint = nextWaypoint;
            total += nextLength <= 0
                ? nextLength + 6
                : nextLength;

        }

        return total;
    }

    public static int Part02(string data)
    {
        InitMap();
        int currentWaypoint = MapCharToInt('r');
        int[] counts = new int[7];

        foreach (char nextChar in data)
            counts[MapCharToInt(nextChar)]++;

        int total = counts[1] * 6; //eliminate r moves
        int iterations = data.Length - counts[1];
        counts[1] = 0;
        // 6 + 5 = 11 - 6 = 5

        int nextWaypoint;
        int add = 5;
        while (iterations > 0)
        {
            nextWaypoint = currentWaypoint + add;
            if (nextWaypoint > 6)
                nextWaypoint -= 6;

            if (counts[nextWaypoint] > 0)
            {
                total += add;
                counts[nextWaypoint]--;
                add = 6;
                iterations--;
                currentWaypoint = nextWaypoint;
            }
            else
            {
                add--;
                if (add == 0)
                    add = 6;
            }
        }

        return total;
    }

    private static void InitMap()
    {
        //string route = "roygbv";
        _map = new int[122];
        _map[114] = 1; // r
        _map[111] = 2; // o
        _map[121] = 3; // y
        _map[103] = 4; // g
        _map[98]  = 5; // b
        _map[118] = 6; // v
    }

    private static int MapCharToInt(char value)
    {
        return _map[value];
    }
}