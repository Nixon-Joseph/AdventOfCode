namespace AdventOfCode.Puzzles._2026.Day5
{
    public class Solution1 : SolutionBase
    {
        protected override object DoSolve()
        {
            var buttons = ReadInputFromFile();
            var sum = 0L;
            var foundValues = new HashSet<long>();
            var val = 0L;
            foreach (var button1 in buttons)
            {
                var result1 = PressButton(button1, val);
                if (foundValues.Add(result1))
                {
                    sum += result1;
                }
                foreach (var button2 in buttons)
                {
                    var result2 = PressButton(button2, result1);
                    if (foundValues.Add(result2))
                    {
                        sum += result2;
                    }
                    foreach (var button3 in buttons)
                    {
                        var result3 = PressButton(button3, result2);
                        if (foundValues.Add(result3))
                        {
                            sum += result3;
                        }
                    }
                }
            }
            return sum;
        }
    }
}
