namespace YarovyiRostyslav29._12
{
    // 1 Завдання
    //internal class Program
    //{
    //    public static (T, T) Swap<T>(T a, T b)
    //    {
    //        return (b, a);
    //    }
    //    static void Main(string[] args)
    //    {
    //        int x = 10, y = 20;
    //        (x, y) = Swap(x, y);
    //        Console.WriteLine($" x = {x}, y = {y}");

    //        string c = "Hello", d = "World!";
    //        (c, d) = Swap(c, d);
    //        Console.WriteLine($"{c} {d}");
    //    }
    //}


    //-------------------------------------------------------------------------------------


    // 2 Завдання

    //public class QueuesPriorities<T>
    //{
    //    private List<(T Item, int Priority)> queue = new List<(T, int)>();

    //    public int Count => queue.Count;

    //    public bool IsEmpty => queue.Count == 0;

    //    public void insert(T item, int priority)
    //    {
    //        queue.Add((item, priority));
    //    }

    //    public T Peek()
    //    {
    //        int minIndex = 0;
    //        for (int i = 1; i < queue.Count; i++)
    //        {
    //            if (queue[i].Priority < queue[minIndex].Priority)
    //            {
    //                minIndex = i;
    //            }
    //        }
    //        return queue[minIndex].Item;
    //    }

    //    public T exrect_min()
    //    {
    //        int minIndex = 0;
    //        for (int i = 1; i < queue.Count; i++)
    //        {
    //            if (queue[i].Priority < queue[minIndex].Priority)
    //            {
    //                minIndex = i;
    //            }
    //        }
    //        T minItem = queue[minIndex].Item;

    //        List<(T, int)> newQueen = new List<(T, int)>();
    //        for (int i = 0; i < queue.Count; i++)
    //        {
    //            if(i != minIndex)
    //            {
    //                newQueen.Add(queue[i]);
    //            }
    //        }
    //        queue = newQueen;

    //        return minItem;
    //    }

    //    public void remove()
    //    {
    //        queue = new List<(T, int)>();
    //    }
    //}

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        QueuesPriorities<string> queue = new QueuesPriorities<string>();
    //        queue.insert("Low priority", 3);
    //        queue.insert("High priority", 1);
    //        queue.insert("Medium priority", 2);

    //        if (!queue.IsEmpty)
    //        {
    //            Console.WriteLine($"First: {queue.Peek()}");
    //            Console.WriteLine("--------------------------------------");
    //        }

    //        while(!queue.IsEmpty)
    //        {
    //            Console.WriteLine(queue.exrect_min());
    //        }
    //    }
    //}


    //------------------------------------------------------------------------------------


    // 3 Завдання

    //public class CircularQueue<T>
    //{
    //    private T[] buffer;
    //    private int head;
    //    private int tail;
    //    private int count;

    //    public int Capacity { get; }
    //    public int Count => count;
    //    public bool IsEmpty => count == 0;
    //    public bool IsFull => count == Capacity;

    //    public CircularQueue(int capacity)
    //    {
    //        Capacity = capacity;
    //        buffer = new T[capacity];
    //        head = 0;
    //        tail = 0;
    //        count = 0;
    //    }

    //    public void Equeue(T item)
    //    {
    //        if (IsFull)
    //        {
    //            return;
    //        }

    //        buffer[tail] = item;
    //        tail = (tail + 1) % Capacity;
    //        count++;
    //    }

    //    public T Dequeue()
    //    {
    //        T item = buffer[head];
    //        head = (head + 1) % Capacity;
    //        count--;
    //        return item;
    //    }

    //    public T Peek()
    //    {
    //        return buffer[head];
    //    }
    //}

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        CircularQueue<int> queue = new CircularQueue<int>(3);

    //        queue.Equeue(1);
    //        queue.Equeue(2);
    //        queue.Equeue(3);

    //        if (!queue.IsEmpty)
    //        {
    //            Console.WriteLine(queue.Peek());
    //        }

    //        if (!queue.IsEmpty)
    //        {
    //            Console.WriteLine(queue.Dequeue());
    //        }
    //    }
    //}


    //------------------------------------------------------------------------------------


    // 4 Завдання

    //public class SinglyLinkedList<T>
    //{
    //    public class Node
    //    {
    //        public T Value;
    //        public Node Next;
    //        public Node(T value)
    //        {
    //            Value = value;
    //            Next = this;
    //        }
    //    }

    //    private Node head;
    //    private Node tail;
    //    private int count;

    //    public int Count => count;
    //    public bool IsEmpty => count == 0;

    //    public SinglyLinkedList()
    //    {
    //        count = 0;
    //    }

    //    public Node GetLast()
    //    {
    //        Node current = head;
    //        for (int i = 1; i < count; i++)
    //        {
    //            current = current.Next;
    //        }
    //        return current;
    //    }

    //    public void AddFirst(T value)
    //    {
    //        Node newNode = new Node(value);

    //        if (IsEmpty)
    //        {
    //            head = newNode;
    //            tail = newNode;
    //        }
    //        else
    //        {
    //            Node last = GetLast();
    //            newNode.Next = head;
    //            head = newNode;
    //            last.Next = head;
    //        }
    //        count++;
    //    }

    //    public T PeekFirst()
    //    {
    //        return head.Value;
    //    }

    //    public T RemoveFirst()
    //    {
    //        T value = head.Value;

    //        if (count == 1)
    //        {
    //            count = 0;
    //            return value;
    //        }

    //        Node last = GetLast();
    //        head = head.Next;
    //        last.Next = head;
    //        count--;

    //        return value;
    //    }

    //    public void remove()
    //    {
    //        count = 0;
    //    }
    //}

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        SinglyLinkedList<int> list = new SinglyLinkedList<int>();

    //        list.AddFirst(10);
    //        list.AddFirst(20);
    //        list.AddFirst(5);

    //        Console.WriteLine(list.PeekFirst());

    //        while (!list.IsEmpty)
    //        {
    //            Console.WriteLine(list.RemoveFirst());
    //        }
    //    }
    //}


    //------------------------------------------------------------------------------------


    // 5 Завдання

    //public class DoublyLinkedList<T>
    //{
    //    public class Node
    //    {
    //        public T Value;
    //        public Node Next;
    //        public Node Prev;

    //        public Node(T value)
    //        {
    //            Value = value;
    //            Next = this;
    //            Prev = this;
    //        }
    //    }

    //    private Node sentinel;
    //    private int count;

    //    public int Count => count;
    //    public bool IsEmpty => count == 0;

    //    public DoublyLinkedList(T initalValue)
    //    {
    //        sentinel = new Node(initalValue);
    //        sentinel.Next = sentinel;
    //        sentinel.Prev = sentinel;
    //        count = 1;
    //    }

    //    public void AddFirst(T value)
    //    {
    //        Node newNode = new Node(value);

    //        newNode.Next = sentinel.Next;
    //        newNode.Prev = sentinel;
    //        sentinel.Next.Prev = newNode;
    //        sentinel.Next = newNode;

    //        count++;
    //    }

    //    public void AddLast(T value)
    //    {
    //        Node newNode = new Node(value);

    //        newNode.Prev = sentinel.Prev;
    //        newNode.Next = sentinel;
    //        sentinel.Prev.Next = newNode;
    //        sentinel.Prev = newNode;

    //        count++;
    //    }

    //    public T FirstPeek()
    //    {
    //        return sentinel.Next.Value;
    //    }

    //    public T LastPeek()
    //    {
    //        return sentinel.Prev.Value;
    //    }

    //    public T RemoveFirst()
    //    {
    //        if (IsEmpty)
    //        {
    //            return sentinel.Value;
    //        }

    //        Node first = sentinel.Next;
    //        sentinel.Next = first.Next;
    //        first.Next.Prev = sentinel;
    //        count--;

    //        return first.Value;
    //    }

    //    public T RemoveLast()
    //    {
    //        if (IsEmpty)
    //        {
    //            return sentinel.Value;
    //        }

    //        Node last = sentinel.Prev;
    //        sentinel.Prev = last.Prev;
    //        last.Prev.Next = sentinel;
    //        count--;

    //        return last.Value;
    //    }

    //    public void Reset(T newValue)
    //    {
    //        sentinel.Value = newValue;
    //        sentinel.Next = sentinel;
    //        sentinel.Prev = sentinel;
    //        count = 1;
    //    }
    //}

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        DoublyLinkedList<int> list = new DoublyLinkedList<int>(0);

    //        list.AddFirst(10);
    //        list.AddLast(20);
    //        list.AddLast(5);

    //        Console.WriteLine(list.FirstPeek());
    //        Console.WriteLine(list.LastPeek());

    //        while (list.Count > 1)
    //        {
    //            Console.WriteLine(list.RemoveFirst());
    //        }
    //        Console.WriteLine(list.FirstPeek());
    //    }
    //}


    //------------------------------------------------------------------------------------


    // 6 Завдання

    public static class MedianHelper
    {
        public static T FindMedian<T>(IEnumerable<T> collection) 
            where T : IComparable<T>
        {
            List<T> data = new List<T>();
            foreach (T item in collection)
            {
                data.Add(item);
            }

            if (data.Count == 0)
            {
                throw new InvalidOperationException("Collection is empty");
            }

            for (int i = 0; i < data.Count - 1; i++)
            {
                for (int j = 0; j < data.Count - i - 1; j++)
                {
                    if (data[j].CompareTo(data[i]) > 0)
                    {
                        T temp = data[j];
                        data[j] = data[j + 1];
                        data[j + 1] = temp;
                    }
                }
            }

            int middle = data.Count / 2;
       
            if (data.Count % 2 != 0)
            {
                return data[middle];
            }

            return data[middle - 1];
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var NumbersOdd = new List<int> { 5, 2, 9, 1, 6 };
            var NumbersEven = new List<int> { 4, 1, 7, 9, 3, 8 };

            Console.WriteLine($"Median (numbers, odd): {MedianHelper.FindMedian(NumbersOdd)}");
            Console.WriteLine($"Median (numbers, even): {MedianHelper.FindMedian(NumbersEven)}");

            var WordsOdd = new List<string> { "apple", "banana", "cherry", "date", "fig" };
            var WordsEven = new List<string> { "apple", "banana", "cherry", "date" };

            Console.WriteLine($"Median (rows, odd): {MedianHelper.FindMedian(WordsOdd)}");
            Console.WriteLine($"Median (rows, even): {MedianHelper.FindMedian(WordsEven)}");
        }
    }
}
