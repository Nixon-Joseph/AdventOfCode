namespace AdventOfCode.Puzzles._2026.Day6
{
    public abstract class SolutionBase : BaseSolution<Light[,]>
    {
        internal override Light[,] ReadInputFromFile()
        {
            var lines = File.ReadAllLines("./Puzzles/2026/Day6/Input.txt");
            var lightDict = new Dictionary<int, Light>();
            foreach (var line in lines)
            {
                var lightParts = line.Split("-");
                var light1Id = int.Parse(lightParts[0]);
                var connections = lightParts[1].Split(",").Select(int.Parse).ToList();
                if (!lightDict.TryGetValue(light1Id, out var light))
                {
                    light = new Light(light1Id);
                    lightDict[light1Id] = light;
                }
                foreach (var connectionId in connections)
                {
                    if (!lightDict.TryGetValue(connectionId, out var connectedLight))
                    {
                        connectedLight = new Light(connectionId);
                        lightDict[connectionId] = connectedLight;
                    }
                    light.Connect(connectedLight);
                }
            }
            var lights = lightDict.Values;
            var cornerLights = lights.Where(l => l.IsCorner).ToList();
            var firstCornerLight = cornerLights.First();
            var gridSize = (int)Math.Sqrt(lights.Count());
            var grid = new Light[gridSize, gridSize];
            var topEdgeDone = false;
            foreach (var cornerLight in cornerLights.Skip(1))
            {
                var path = firstCornerLight.PathTo(cornerLight, gridSize);
                if (path.Count() == gridSize)
                {
                    if (!topEdgeDone)
                    {
                        foreach (var (light, index) in path.Select((l, i) => (l, i)))
                        {
                            grid[0, index] = light;
                        }
                        topEdgeDone = true;
                    }
                    else
                    {
                        foreach (var (light, index) in path.Select((l, i) => (l, i)))
                        {
                            grid[index, 0] = light;
                        }
                    }
                }
            }
            foreach (var row in Enumerable.Range(0, gridSize))
            {
                foreach (var col in Enumerable.Range(0, gridSize))
                {
                    if (grid[col, row] == null)
                    {
                        var topLight = row > 0 ? grid[col, row - 1] : null;
                        var leftLight = col > 0 ? grid[col - 1, row] : null;
                        var candidate = new List<Light>([..leftLight!.Connections, ..topLight!.Connections])
                            .Where(l => l != grid[col - 1, row - 1])
                            .GroupBy(l => l.Id)
                            .OrderByDescending(g => g.Count())
                            .Select(g => g.First())
                            .FirstOrDefault();
                        if (candidate != null)
                        {
                            grid[col, row] = candidate;
                        }
                    }
                }
            }
            return grid;
        }
    }

    public class Light: IEquatable<Light>
    {
        public Light() { }

        public Light(int id)
        {
            Id = id;
        }

        private List<Light> _connections = new List<Light>();

        public int Id { get; set; }

        public bool IsEdge => _connections.Count() == 3;

        public bool IsCorner => _connections.Count() == 2;

        public IEnumerable<Light> Connections { get => _connections; }

        public void Connect(Light other)
        {
            if (!_connections.Contains(other))
            {
                _connections.Add(other);
                other.Connect(this);
            }
        }

        /// <summary>
        /// Shortest path from this light to <paramref name="target"/>, inclusive of both ends.
        /// Returns an empty list if there is no path within <paramref name="maxLength"/> lights.
        /// </summary>
        public List<Light> PathTo(Light target, int maxLength = int.MaxValue)
        {
            var queue = new Queue<Light>();
            queue.Enqueue(this);
            var cameFrom = new Dictionary<Light, Light?> { [this] = null };
            var distance = new Dictionary<Light, int> { [this] = 1 };
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                if (current == target)
                {
                    var path = new List<Light>();
                    var node = target;
                    while (node != null)
                    {
                        path.Add(node);
                        node = cameFrom[node];
                    }
                    path.Reverse();
                    return path;
                }
                if (distance[current] >= maxLength)
                {
                    continue;
                }
                foreach (var next in current.Connections)
                {
                    if (!cameFrom.ContainsKey(next))
                    {
                        cameFrom[next] = current;
                        distance[next] = distance[current] + 1;
                        queue.Enqueue(next);
                    }
                }
            }
            return new List<Light>();
        }

        public bool IsConnectedTo(Light other)
        {
            return _connections.Contains(other);
        }

        public bool Equals(Light? other)
        {
            if (other is null) return false;
            return Id == other.Id;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as Light);
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
