namespace AdventOfCode.Puzzles._2025.Day7;

public class Solution1 : SolutionBase
{
    protected override object DoSolve()
    {
        var grid = ReadInputFromFile();
        var splits = 0;
        for (var y = 1; y < grid.GetLength(0) - 1; y++)
        {
            for (var x = 0; x < grid.GetLength(1) - 1; x++)
            {
                var cur = grid[y, x];
                if (cur == '^')
                {
                    if (grid[y - 1, x] == '|')
                    {
                        splits++;
                        if (x > 0)
                        {
                            grid[y, x - 1] = '|';
                        }
                        if (x < grid.GetLength(1) - 1)
                        {
                            grid[y, x + 1] = '|';
                        }
                    }
                }// if the cell above is S or |, continue new line
                else if (grid[y - 1, x] == 'S' || grid[y - 1, x] == '|')
                {
                    grid[y, x] = '|';
                }
            }
        }
        return splits;
    }
}
