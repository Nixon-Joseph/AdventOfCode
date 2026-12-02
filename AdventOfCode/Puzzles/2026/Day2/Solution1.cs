namespace AdventOfCode.Puzzles._2026.Day2
{
    public class Solution1 : SolutionBase
    {
        protected override object DoSolve()
        {
            var path = ReadInputFromFile();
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
