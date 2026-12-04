namespace AdventOfCode.Puzzles._2026.Day3
{
    public class Solution1 : SolutionBase
    {
        protected override object DoSolve()
        {
            var treeMap = ReadInputFromFile();
            var numSquares = 0;
            // loop over the grid to find starting tree '#'
            for (var row = 0; row < treeMap.GetLength(0); row++)
            {
                for (var col = 0; col < treeMap.GetLength(1); col++)
                {
                    // if tree found, look for matching tree on same row to the right
                    if (treeMap[row, col] == '#')
                    {
                        for (var nextCol = col + 1; nextCol < treeMap.GetLength(1); nextCol++)
                        {
                            // if found another tree, check if there is a tree square
                            if (treeMap[row, nextCol] == '#')
                            {
                                var sideLength = nextCol - col;
                                if (row + sideLength < treeMap.GetLength(0))
                                {
                                    var bottomLeft = treeMap[row + sideLength, col];
                                    var bottomRight = treeMap[row + sideLength, nextCol];
                                    if (bottomLeft == '#' && bottomRight == '#')
                                    {
                                        numSquares++;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return numSquares;
        }
    }
}
