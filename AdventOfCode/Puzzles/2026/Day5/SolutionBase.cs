using System.Text.RegularExpressions;

namespace AdventOfCode.Puzzles._2026.Day5
{
    public abstract class SolutionBase : BaseSolution<IEnumerable<string>>
    {
        protected readonly Regex _buttonParser = new Regex(@"^\[(?<inputVal>[\d])?(?<operator>[\/\*]|->|oct|bksp)?(?<target>[\d])?\]$", RegexOptions.Compiled|RegexOptions.IgnoreCase);
        protected long PressButton(string button, long input)
        {
            var match = _buttonParser.Match(button);
            if (!match.Success)
                throw new ArgumentException("Invalid button format", nameof(button));

            var inputVal = match.Groups["inputVal"].Value;
            var operatorVal = match.Groups["operator"].Value;
            var target = match.Groups["target"].Value;

            var output = input;

            string numStr;

            switch (operatorVal)
            {
                case "/":
                    if (input == 0L) break;
                    output /= long.Parse(target);
                    break;
                case "*":
                    if (input == 0L) break;
                    output *= long.Parse(target);
                    break;
                case "->":
                    output = long.Parse(input.ToString().Replace(inputVal, target));
                    break;
                case "oct":
                    if (input == 0L) break;
                    output = long.Parse(Convert.ToString(input, 8));
                    break;
                case "bksp":
                    if (input == 0L) break;
                    numStr = input.ToString();
                    output = numStr.Length > 1 ? long.Parse(numStr.Substring(0, numStr.Length - 1)) : 0L;
                    break;
                default:
                    numStr = input.ToString();
                    output = numStr != "0" ? long.Parse($"{input}{inputVal}") : long.Parse(inputVal);
                    break;
            }
            return output; // Placeholder, replace with actual logic
        }

        internal override IEnumerable<string> ReadInputFromFile()
        {
            var buttons = File.ReadAllText("./Puzzles/2026/Day5/Input.txt").Split(" ").Where(label => !string.IsNullOrWhiteSpace(label));
            return buttons;
        }
    }
}
