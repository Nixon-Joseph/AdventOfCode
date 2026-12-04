using System.Text.RegularExpressions;

namespace AdventOfCode.Puzzles._2026.Day4
{
    public abstract class SolutionBase : BaseSolution<IEnumerable<string>>
    {
        protected readonly Regex _notJustQs = new Regex("[^?]", RegexOptions.Compiled|RegexOptions.IgnoreCase);
        internal override IEnumerable<string> ReadInputFromFile()
        {
            var barcodes = ReadFileAsLines("./Puzzles/2026/Day4/Input.txt");
            return barcodes;
        }
    }
}
