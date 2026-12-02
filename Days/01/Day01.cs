namespace _2026.Days._01;

public static class Day01
{
    public static int[] ImportData()
    {
        return File.ReadAllLines("/mnt/VolD/github/2026AdventOfCode/Days/01/input.txt")
            .Select(int.Parse)
            .ToArray();
    }

    // ppsst. no focus was put on readability, just messing about
    public static int Part01(int[] data)
    {
        int[] counts = new int[1000];
        int[] mostCommonId = new int[3];
        int[] mostCommonCount = new int[3];
        int lowestCount = 0;
        int lowestIndex = 0;

        foreach (int id in data)
        {
            counts[id]++;
            if (counts[id] > lowestCount)
            {
                int existingIndex = -1;
                for (int i = 0; i < 3; i++)
                {
                    if (mostCommonId[i] == id)
                    {
                        existingIndex = i;
                        break;
                    }
                }

                if (existingIndex == -1)
                    existingIndex = lowestIndex;

                mostCommonId[existingIndex] = id;
                mostCommonCount[existingIndex] = lowestCount = counts[id];
                for (int i = 0; i < 3; i++)
                {
                    if (mostCommonCount[i] < lowestCount)
                    {
                        lowestCount = mostCommonCount[i];
                        lowestIndex = i;
                    }
                }
            }
        }

        int answer = mostCommonId[0] * mostCommonId[1] * mostCommonId[2];
        return answer;
    }

    public static int Part01_Attempt2(int[] data)
    {
        int[] counts = new int[1000];
        int[] mostCommonId = new int[3];
        int[] mostCommonCount = new int[3];
        int lowestCount = 0;
        int lowestIndex = 0;

        foreach (int id in data)
        {
            counts[id]++;
        }

        for (int id = 1; id < counts.Length; id++)
        {
            int count = counts[id];
            if (count == 0 || count <= lowestCount)
                continue;

            mostCommonId[lowestIndex] = id;
            mostCommonCount[lowestIndex] = lowestCount = counts[id];
            for (int i = 0; i < 3; i++)
            {
                if (mostCommonCount[i] < lowestCount)
                {
                    lowestCount = mostCommonCount[i];
                    lowestIndex = i;
                }
            }
        }

        int answer = mostCommonId[0] * mostCommonId[1] * mostCommonId[2];
        return answer;
    }

    public static int Part02(int[] data)
    {
        int[] counts = new int[1000];
        int[] leastCommonId = new int[3];
        int[] leastCommonCount = { int.MaxValue, int.MaxValue, int.MaxValue };
        int highestCount = int.MaxValue;
        int highestIndex = 0;

        foreach (int id in data)
        {
            counts[id]++;
        }

        for (int id = 1; id < counts.Length; id++)
        {
            int count = counts[id];
            if (count == 0 || count >= highestCount)
                continue;

            leastCommonCount[highestIndex] = count;
            leastCommonId[highestIndex] = id;
            highestCount = 0;

            for (int i = 0; i < 3; i++)
            {
                if (leastCommonCount[i] > highestCount)
                {
                    highestCount = leastCommonCount[i];
                    highestIndex = i;
                }
            }
        }

        int answer = leastCommonId[0] * leastCommonId[1] * leastCommonId[2];
        return answer;
    }
}
