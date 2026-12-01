namespace AdventOfCode.Puzzles._2025.Day7;

public class Solution2 : SolutionBase
{
    protected override object DoSolve()
    {
        var grid = ReadInputFromFile();
        var timelines = 0;
        for (var x = 1; x < grid.GetLength(1) - 1; x++)
        {
            var cur = grid[2, x];
            if (cur == '^')
            {
                timelines += TraverseTimeline(grid, x, 2);
                break;
            }
        }
        return timelines;
    }

    private readonly Dictionary<(int x, int y), int> _CheckedTimelines = new();

    // recursive function to traverse both paths of a split, and return the total number of timelines
    private int TraverseTimeline(char[,] grid, int startX, int startY)
    {
        var timelines = 0;
        var maxY = grid.GetLength(0);
        // left path
        var leftY = startY;
        var leftX = startX - 1;
        if (!_CheckedTimelines.ContainsKey((leftX, leftY)))
        {
            while (leftY < maxY)
            {
                if (grid[leftY, leftX] == '^')
                {
                    var tmp = TraverseTimeline(grid, leftX, leftY);
                    _CheckedTimelines.Add((startX - 1, startY), tmp);
                    timelines += tmp;
                    break;
                }
                leftY++;
            }
            timelines++;
        }
        // else
        // {
        //     timelines += _CheckedTimelines[(leftX, leftY)];
        // }
        // right path
        var rightY = startY;
        var rightX = startX + 1;
        if (!_CheckedTimelines.ContainsKey((rightX, rightY)))
        {
            while (rightY < maxY)
            {
                if (grid[rightY, rightX] == '^')
                {
                    var tmp = TraverseTimeline(grid, rightX, rightY);
                    _CheckedTimelines.Add((startX + 1, startY), tmp);
                    timelines += tmp;
                    break;
                }
                rightY++;
            }
            timelines++;
        }
        // else
        // {
        //     timelines += _CheckedTimelines[(rightX, rightY)];
        // }
        return timelines;
    }
}
