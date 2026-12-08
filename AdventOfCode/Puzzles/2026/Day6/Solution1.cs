namespace AdventOfCode.Puzzles._2026.Day6
{
    public class Solution1 : SolutionBase
    {
        protected override object DoSolve()
        {
            var grid = ReadInputFromFile();
            var gridSize = grid.GetLength(0);
            var centerItem = grid[gridSize / 2, gridSize / 2];
            return centerItem.Id;
        }
    }
}
