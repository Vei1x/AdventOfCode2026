namespace AdventOfCode2026;

internal class Day1 : IQuiz
{
    public void Solve()
    {
        var identicalIds = File.ReadAllLines("inputs/01.txt")
            .Select(int.Parse)
            .GroupBy(id => id)
            .ToDictionary(g => g.Key, g => g.Count() );

        var mostCommonIds = identicalIds
            .OrderByDescending(id => id.Value);
        
        var leastCommonIds = identicalIds
            .OrderBy(id => id.Value);
        
        Console.WriteLine(Multiply(mostCommonIds));
        Console.WriteLine(Multiply(leastCommonIds));
    }

    private static int Multiply(IEnumerable<KeyValuePair<int, int>> ids)
    {
        return ids.Take(3)
            .Select(kvp => kvp.Key)
            .Aggregate((i, current) => i * current);
    }
}

