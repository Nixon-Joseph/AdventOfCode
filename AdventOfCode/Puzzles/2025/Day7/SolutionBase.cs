namespace AdventOfCode.Puzzles._2025.Day7;

public abstract class SolutionBase : BaseSolution<char[,]>
{
    internal override char[,] ReadInputFromFile()
    {
        return ReadInputFileAsCharArray("./Puzzles/2025/Day7/Input.txt");
    }
}
