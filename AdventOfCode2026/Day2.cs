namespace AdventOfCode2026;

internal class Day2 : IQuiz
{
    public void Solve()
    {
        var program = File.ReadAllText("inputs/02.txt").ToCharArray();
        var currentWaypoint = 'r';
        var totalDistance = 0;

        foreach (var nextWaypoint in program)
        {
            totalDistance += GetDistance(GetIndex(currentWaypoint), GetIndex(nextWaypoint));
            currentWaypoint = nextWaypoint;
        }
        
        Console.WriteLine($"Total distance: {totalDistance}");
    }

    private static int GetDistance(int currentIndex, int targetIndex)
    {
        var distance = targetIndex - currentIndex;
        return (distance > 0) ? distance : distance + 6;
    }

    private static int GetIndex(char waypoint) => waypoint switch
    {
        'r' => 0,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        _ => throw new Exception()
    };
}