namespace AdventOfCode.Puzzles._2026.Day1
{
    public abstract class SolutionBase : BaseSolution<IEnumerable<int>>
    {
        internal override IEnumerable<int> ReadInputFromFile()
        {
            var parts = new List<int>();
            var lines = File.ReadLines("./Puzzles/2026/Day1/Input.txt");
            foreach (var line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    parts.Add(int.Parse(line));
                }
            }
            return parts;
        }
    }
}
