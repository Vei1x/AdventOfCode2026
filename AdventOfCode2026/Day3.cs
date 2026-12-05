namespace AdventOfCode2026;

public class Day3 : IQuiz
{
    public void Solve()
    {
        var input = File.ReadAllLines("inputs/03.txt");
        var forestMap = GetForestMap(input);
        var treeCoordinates = FindAllTrees(forestMap).ToList();

        var solution1 = GetSolution1(treeCoordinates);
        Console.WriteLine($"Total squares: {solution1}");

        var solution2 = GetSolution2(treeCoordinates);
        Console.WriteLine($"Total squares: {solution2}");
    }

    private static int GetSolution2(IEnumerable<(int row, int col)> trees)
    {
        var list = trees.ToList();
        var count = 0;

        for (var i = 0; i < list.Count; i++)
        {
            var a = list[i];

            for (var j = i + 1; j < list.Count; j++)
            {
                var b = list[j];
                // swapped row and col
                var (col, row) = (b.row - a.row, b.col - a.col);
                if (row > 0)
                {
                    var c = (a.row + row, a.col - col);
                    var d = (b.row + row, b.col - col);
                    if (list.Contains(c) && list.Contains(d))
                    {
                        count++;
                    }
                }
            }
        }

        return count;
    }

    private static int GetSolution1(IEnumerable<(int row, int col)> trees)
    {
        var list = trees.ToList();
        var count = 0;

        for (var i = 0; i < list.Count; i++)
        {
            var a = list[i];

            for (var j = i + 1; j < list.Count && list[j].row == a.row; j++)
            {
                var length = list[j].Item2 - a.col;
                var c = (a.row + length, Item2: a.col);
                var d = (a.row + length, a.col + length);

                if (list.Contains(c) && list.Contains(d))
                {
                    count++;
                }
            }
        }
        return count;
    }

    private static int[,] GetForestMap(string[] inputMap)
    {
        var columnCount = inputMap[0].Length;
        var rowCount = inputMap.Length;

        var forestMap = new int[rowCount, columnCount];

        for (var row = 0; row < rowCount; row++)
        {
            // 1st row of trees
            var treeLine = inputMap[row].ToCharArray();

            for (var column = 0; column < columnCount; column++)
            {
                // save tree [x,y] coordinates
                forestMap[row, column] = IsTree(treeLine[column]);
            }
        }

        return forestMap;
    }

    private static IEnumerable<(int row, int col)> FindAllTrees(int[,] map)
    {
        for (var row = 0; row < map.GetLength(0); row++)
        {
            for (var col = 0; col < map.GetLength(1); col++)
            {
                if (map[row, col] == 1) yield return (row, col);
            }
        }
    }

    private static int IsTree(char symbol) => symbol switch
    {
        '.' => 0,
        '#' => 1,
        _ => 0
    };
}