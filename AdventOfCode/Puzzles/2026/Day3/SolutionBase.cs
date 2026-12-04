namespace AdventOfCode.Puzzles._2026.Day3
{
    public abstract class SolutionBase : BaseSolution<char[,]>
    {
        internal override char[,] ReadInputFromFile()
        {
            var treeMap = ReadInputFileAsCharArray("./Puzzles/2026/Day3/Input.txt");
            return treeMap;
        }
    }
}
