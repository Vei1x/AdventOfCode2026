namespace AdventOfCode2026;

internal class Day2 : IQuiz
{
    public void Solve()
    {
        var program = File.ReadAllText("inputs/02.txt").ToCharArray();

        Console.WriteLine($"Part 1: {SolvePart1(program)}");
        Console.WriteLine($"Part 2: {SolvePart2(program)}");
    }

    private static int SolvePart1(char[] program)
    {
        var currentIndex = GetColorIndex('r');
        var totalDistance = 0;

        foreach (var nextWaypoint in program)
        {
            var nextIndex = GetColorIndex(nextWaypoint);
            totalDistance += GetDistance(currentIndex, nextIndex);
            currentIndex = nextIndex;
        }

        return totalDistance;
    }

    private static int SolvePart2(char[] program)
    {
        var currentIndex = GetColorIndex('r');
        var totalDistance = 0;

        var colorCounts = CountColors(program);

        foreach (var _ in program)
        {
            var distance = GetFarthestDistance(currentIndex, colorCounts);
            totalDistance += distance;
            currentIndex = (currentIndex + distance) % 6;
            colorCounts[currentIndex]--;
        }

        return totalDistance;
    }

    private static int GetDistance(int currentIndex, int targetIndex)
    {
        var distance = targetIndex - currentIndex;
        return (distance > 0) ? distance : distance + 6;
    }

    private static int[] CountColors(char[] program)
    {
        var count = new int[6];
        foreach (var c in program)
        {
            var indexOfColour = GetColorIndex(c);
            count[indexOfColour]++;
        }
        
        return count;
    }
    
    private static int GetColorIndex(char waypoint) => waypoint switch
    {
        'r' => 0,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        _ => throw new Exception()
    };
    
    private static int GetFarthestDistance(int currentIndex, int[] colorCounts)
    {
        var target = 0;
        for (var d = 6; d >= 1; d--)
        {
            target = (currentIndex + d) % 6;

            if (colorCounts[target] != 0)
            {
                return d;
            }
        }
        
        return target;
    }
}

