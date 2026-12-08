namespace AdventOfCode.Puzzles._2026.Day6
{
    public class Solution2 : SolutionBase
    {
        protected override object DoSolve()
        {
            var grid = ReadInputFromFile();
            var targetPositions = new Dictionary<int, (int col, int row)>()
            {
                { 1, (47, 30) }, // 13, 4
                { 2, (29, 59) }, // 31, 33
                { 3, (56, 35) }  // 4, 9
            };
            var containerGrid = new Light[200, 200];
            (int col, int row) onePos = (-1, -1);
            // place the initial grid into the container grid
            for (var row = 0; row < grid.GetLength(0); row++)
            {
                for (var col = 0; col < grid.GetLength(1); col++)
                {
                    if (grid[col, row].Id == 1)
                        onePos = (col, row);
                    containerGrid[col, row] = grid[col, row];
                }
            }
            if (onePos.col != targetPositions[1].col || onePos.row != targetPositions[1].row)
            {
                // shift whole grid inside containerGrid until onePos matches targetPositions[1]
                var shiftX = targetPositions[1].col - onePos.col;
                var shiftY = targetPositions[1].row - onePos.row;
                ShiftGrid(containerGrid, shiftX, shiftY);
            }
            FlipGridAroundColumn(containerGrid, targetPositions[1].col);
            PrintGrid(containerGrid);
            for (var row = 0; row < containerGrid.GetLength(0); row++)
            {
                for (var col = 0; col < containerGrid.GetLength(1); col++)
                {
                    var light = containerGrid[col, row];
                    if (light != null && light.Id == 2026)
                    {
                        return $"{col},{row}";
                    }
                }
            }
            return $"Not found";
        }

        private void PrintGrid(Light[,] grid, string path = "./Puzzles/2026/Day6/Grid.txt")
        {
            using var writer = new StreamWriter(path);
            for (var col = 0; col < grid.GetLength(1); col++)
            {
                writer.Write(col.ToString().PadLeft(6));
            }
            writer.WriteLine();
            for (var row = 0; row < grid.GetLength(0); row++)
            {
                writer.Write(row.ToString().PadLeft(2) + ":");
                for (var col = 0; col < grid.GetLength(1); col++)
                {
                    writer.Write((grid[col, row]?.Id.ToString() ?? "").PadLeft(4));
                    if (col < grid.GetLength(1) - 1)
                        writer.Write("--");
                }
                writer.WriteLine();
                if (row < grid.GetLength(0) - 1)
                {
                    writer.Write("   ");
                    for (var col = 0; col < grid.GetLength(1); col++)
                    {
                        writer.Write("  |   ");
                    }
                    writer.WriteLine();
                }
            }
        }

        private void ShiftGrid(Light[,] grid, int shiftX, int shiftY)
        {
            var width = grid.GetLength(0);
            var height = grid.GetLength(1);
            var source = (Light[,])grid.Clone();

            for (var x = 0; x < width; x++)
            {
                for (var y = 0; y < height; y++)
                {
                    var srcX = x - shiftX;
                    var srcY = y - shiftY;
                    grid[x, y] = srcX >= 0 && srcX < width && srcY >= 0 && srcY < height
                        ? source[srcX, srcY]
                        : null!;
                }
            }
        }

        private void RotateGridAroundPoint(Light[,] grid, int centerX, int centerY)
        {
            var width = grid.GetLength(0);
            var height = grid.GetLength(1);
            var source = (Light[,])grid.Clone();

            for (var x = 0; x < width; x++)
            {
                for (var y = 0; y < height; y++)
                {
                    var dx = x - centerX;
                    var dy = y - centerY;
                    var srcX = centerX + dy;
                    var srcY = centerY - dx;

                    grid[x, y] = srcX >= 0 && srcX < width && srcY >= 0 && srcY < height
                        ? source[srcX, srcY]
                        : null!;
                }
            }
        }

        private void FlipGridAroundColumn(Light[,] grid, int col)
        {
            var width = grid.GetLength(0);
            var height = grid.GetLength(1);
            var source = (Light[,])grid.Clone();

            for (var x = 0; x < width; x++)
            {
                var srcX = 2 * col - x;
                for (var y = 0; y < height; y++)
                {
                    grid[x, y] = srcX >= 0 && srcX < width ? source[srcX, y] : null!;
                }
            }
        }

        private void FlipGridAroundRow(Light[,] grid, int row)
        {
            var width = grid.GetLength(0);
            var height = grid.GetLength(1);
            var source = (Light[,])grid.Clone();

            for (var y = 0; y < height; y++)
            {
                var srcY = 2 * row - y;
                for (var x = 0; x < width; x++)
                {
                    grid[x, y] = srcY >= 0 && srcY < height ? source[x, srcY] : null!;
                }
            }
        }
    }
}
