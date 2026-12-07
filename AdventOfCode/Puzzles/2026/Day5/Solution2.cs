namespace AdventOfCode.Puzzles._2026.Day5
{
    public class Solution2 : SolutionBase
    {
        protected override object DoSolve()
        {
            var buttons = ReadInputFromFile();
            var foundValues = new HashSet<long>();
            TestButtons(buttons, 0L, foundValues);
            return foundValues.Sum();
        }

        private void TestButtons(IEnumerable<string> buttons, long input, HashSet<long> foundValues)
        {
            foreach (var button in buttons)
            {
                var result = PressButton(button, input);
                if (result < 10000 && foundValues.Add(result))
                {
                    TestButtons(buttons, result, foundValues);
                }
            }
        }
    }
}
