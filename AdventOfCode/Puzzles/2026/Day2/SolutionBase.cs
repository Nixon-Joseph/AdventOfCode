namespace AdventOfCode.Puzzles._2026.Day2
{
    public abstract class SolutionBase : BaseSolution<IEnumerable<char>>
    {
        internal CircularLinkedList<char> CircularList { get; } = new CircularLinkedList<char>();
        internal override IEnumerable<char> ReadInputFromFile()
        {
            var input = ReadInputFileAsCharArraySingle("./Puzzles/2026/Day2/Input.txt");
            var listItems = new[] { 'r', 'o', 'y', 'g', 'b', 'v' };
            foreach (var c in listItems)
            {
                CircularList.Add(c);
            }
            return input;
        }
    }

    public class CircularLinkedList<T>
    {
        private ListNode<T>? head;
        private ListNode<T>? tail;
        private ListNode<T>? _current;
        public CircularLinkedList()
        {
            head = null;
            tail = null;
            _current = null;
        }
        public void Add(T value)
        {
            var newNode = new ListNode<T>(value);
            if (head == null)
            {
                head = newNode;
                tail = newNode;
                head.Next = head;
                head.Previous = head;
                _current = head;
            }
            else
            {
                tail!.Next = newNode;
                newNode.Previous = tail;
                newNode.Next = head;
                head.Previous = newNode;
                tail = newNode;
            }
        }

        public ListNode<T>? Head => head;
        public ListNode<T>? Tail => tail;
        public ListNode<T>? Current => _current;

        public void MoveNext()
        {
            if (_current != null)
            {
                _current = _current.Next;
            }
        }
        public void MovePrevious()
        {
            if (_current != null)
            {
                _current = _current.Previous;
            }
        }
        public void Move(int distance)
        {
            if (distance >= 0)
            {
                for (var i = 0; i < distance; i++)
                {
                    MoveNext();
                }
            }
            else
            {
                for (var i = 0; i < -distance; i++)
                {
                    MovePrevious();
                }
            }
        }
        public int DistanceToNext(T item)
        {
            if (_current == null) return -1;
            var distance = 0;
            var node = _current;
            if (EqualityComparer<T>.Default.Equals(node.Value, item))
            {
                node = node.Next;
                distance++;
            }
            while (node != null && !EqualityComparer<T>.Default.Equals(node.Value, item) && distance < int.MaxValue)
            {
                node = node.Next;
                distance++;
            }
            return distance;
        }
    }

    public class ListNode<T>
    {
        public T Value { get; set; }
        public ListNode<T>? Next { get; set; }
        public ListNode<T>? Previous { get; set; }

        public ListNode(T value)
        {
            Value = value;
            Next = null;
            Previous = null;
        }
    }
}
