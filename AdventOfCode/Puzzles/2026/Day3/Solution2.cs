namespace AdventOfCode.Puzzles._2026.Day3
{
    public class Solution2 : SolutionBase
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
                    if (treeMap[row, col] == '#')
                    {
                        var rotationOffset = 0;
                        while (rotationOffset < treeMap.GetLength(0) - row)
                        {
                            for (var nextCol = col + 1; nextCol < treeMap.GetLength(1); nextCol++)
                            {
                                // if found another tree, check if there is a tree square
                                if (treeMap[row + rotationOffset, nextCol] == '#')
                                {
                                    var sideLength = nextCol - col;
                                    if (row + rotationOffset + sideLength < treeMap.GetLength(0) && col - rotationOffset >= 0)
                                    {
                                        var bottomLeft = treeMap[row + sideLength, col - rotationOffset];
                                        var bottomRight = treeMap[row + rotationOffset + sideLength, nextCol - rotationOffset];
                                        if (bottomLeft == '#' && bottomRight == '#')
                                        {
                                            numSquares++;
                                        }
                                    }
                                }
                            }
                            rotationOffset++;
                        }
                    }
                }
            }
            return numSquares;
        }
    }
}
