using MoreLinq.Extensions;

namespace AdventOfCode.Puzzles._2026.Day1
{
    public class Solution2 : SolutionBase
    {
        protected override object DoSolve()
        {
            
            var ids = ReadInputFromFile();
            var frequencyDict = new Dictionary<int, int>();
            foreach (var id in ids)
            {
                if (frequencyDict.ContainsKey(id))
                {
                    frequencyDict[id]++;
                }
                else
                {
                    frequencyDict[id] = 1;
                }
            }
            return frequencyDict.Select(kvp => new { Id = kvp.Key, Frequency = kvp.Value }).OrderBy(x => x.Frequency).Take(3).Select(x => x.Id).Aggregate((a, b) => a * b);
        }
    }
}
