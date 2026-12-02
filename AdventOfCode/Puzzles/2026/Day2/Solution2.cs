using MoreLinq.Extensions;

namespace AdventOfCode.Puzzles._2026.Day2
{
    public class Solution2 : SolutionBase
    {
        protected override object DoSolve()
        {
            var orderPattern = "rvbgyo";
            var path = ReadInputFromFile().OrderBy(x => orderPattern.IndexOf(x)).ToList();
            var pathIndex = 0;
            var totalDistance = 0;
            while (pathIndex < path.Count())
            {
                var distance = CircularList.DistanceToNext(path.ElementAt(pathIndex++));
                if (distance == -1) break;
                CircularList.Move(distance);
                totalDistance += distance;
            }
            return totalDistance;
        }
    }
}
