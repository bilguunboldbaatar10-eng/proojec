using System;

namespace TrafficSim
{
    // ============================================================
    // 1) Тойрог массив Queue (Circular array) - өөрөө бичсэн
    // ============================================================
    public class CircularQueue<T>
    {
        private T[] _items;
        private int _head;   // дараагийн гарах элементийн индекс
        private int _count;

        public CircularQueue(int capacity = 4)
        {
            if (capacity < 1) throw new ArgumentException("Багтаамж 1-ээс бага байж болохгүй");
            _items = new T[capacity];
        }

        public int Count => _count;
        public int Capacity => _items.Length;
        public bool IsEmpty => _count == 0;
        public bool IsFull => _count == _items.Length;

        // Амортизацитай O(1). Дүүрсэн үед массивыг 2 дахин томруулна (O(n)).
        public void Enqueue(T item)
        {
            if (IsFull) Grow();
            _items[(_head + _count) % _items.Length] = item;
            _count++;
        }

        // O(1)
        public T Dequeue()
        {
            if (IsEmpty) throw new InvalidOperationException("Дараалал хоосон байна");
            T item = _items[_head];
            _items[_head] = default(T);
            _head = (_head + 1) % _items.Length;
            _count--;
            return item;
        }

        // O(1)
        public T Peek()
        {
            if (IsEmpty) throw new InvalidOperationException("Дараалал хоосон байна");
            return _items[_head];
        }

        public void Clear()
        {
            for (int i = 0; i < _items.Length; i++) _items[i] = default(T);
            _head = 0;
            _count = 0;
        }

        private void Grow()
        {
            T[] bigger = new T[_items.Length * 2];
            for (int i = 0; i < _count; i++)
                bigger[i] = _items[(_head + i) % _items.Length];
            _items = bigger;
            _head = 0;
        }
    }

    // ============================================================
    // 2) Нэг холбоост жагсаалт (Linked List) - өөрөө бичсэн
    // ============================================================
    public class LinkedNode<T>
    {
        public T Value;
        public LinkedNode<T> Next;
        public LinkedNode(T value) { Value = value; }
    }

    public class SinglyLinkedList<T>
    {
        private LinkedNode<T> _head;
        private LinkedNode<T> _tail;
        private int _count;

        public int Count => _count;
        public bool IsEmpty => _count == 0;

        // O(1)
        public void AddFirst(T value)
        {
            LinkedNode<T> n = new LinkedNode<T>(value);
            n.Next = _head;
            _head = n;
            if (_tail == null) _tail = n;
            _count++;
        }

        // O(1) - tail заагчтай тул
        public void AddLast(T value)
        {
            LinkedNode<T> n = new LinkedNode<T>(value);
            if (_tail == null) { _head = n; _tail = n; }
            else { _tail.Next = n; _tail = n; }
            _count++;
        }

        // O(1)
        public T RemoveFirst()
        {
            if (_head == null) throw new InvalidOperationException("Жагсаалт хоосон байна");
            T v = _head.Value;
            _head = _head.Next;
            if (_head == null) _tail = null;
            _count--;
            return v;
        }

        // O(n) - сүүлийн өмнөх зангилааг хайх хэрэгтэй
        public T RemoveLast()
        {
            if (_head == null) throw new InvalidOperationException("Жагсаалт хоосон байна");
            if (_head == _tail)
            {
                T only = _head.Value;
                _head = null; _tail = null; _count = 0;
                return only;
            }
            LinkedNode<T> cur = _head;
            while (cur.Next != _tail) cur = cur.Next;
            T v = _tail.Value;
            cur.Next = null;
            _tail = cur;
            _count--;
            return v;
        }

        // O(n) - эхний таарсан элементийг устгана
        public bool Remove(T value)
        {
            LinkedNode<T> prev = null, cur = _head;
            while (cur != null)
            {
                if (object.Equals(cur.Value, value))
                {
                    if (prev == null) _head = cur.Next; else prev.Next = cur.Next;
                    if (cur == _tail) _tail = prev;
                    _count--;
                    return true;
                }
                prev = cur;
                cur = cur.Next;
            }
            return false;
        }

        // O(n)
        public bool Contains(T value)
        {
            for (LinkedNode<T> c = _head; c != null; c = c.Next)
                if (object.Equals(c.Value, value)) return true;
            return false;
        }

        // O(n)
        public T[] ToArray()
        {
            T[] arr = new T[_count];
            int i = 0;
            for (LinkedNode<T> c = _head; c != null; c = c.Next) arr[i++] = c.Value;
            return arr;
        }

        // Bubble sort - O(n^2)
        public void Sort(Comparison<T> cmp)
        {
            if (_count < 2) return;
            bool swapped;
            do
            {
                swapped = false;
                for (LinkedNode<T> c = _head; c.Next != null; c = c.Next)
                {
                    if (cmp(c.Value, c.Next.Value) > 0)
                    {
                        T tmp = c.Value; c.Value = c.Next.Value; c.Next.Value = tmp;
                        swapped = true;
                    }
                }
            } while (swapped);
        }
    }

    // ============================================================
    // 3) Хоёртын хайлтын мод (BST) - хүлээлтийн хугацааны давтамжийн мод
    //    Түлхүүр = хүлээлтийн хугацаа (с), Count = хэдэн машин
    //    Давхардсан түлхүүр -> Count++ (зангилаа нэмэхгүй)
    // ============================================================
    public class WaitTimeBst
    {
        private class Node
        {
            public int Key;
            public int Count;
            public Node Left, Right;
            public Node(int key) { Key = key; Count = 1; }
        }

        private Node _root;
        private int _total; // нийт тоологдсон утга (давхардлыг оруулаад)

        public int Count => _total;
        public bool IsEmpty => _total == 0;

        // Дундаж O(log k), хамгийн муу O(k)  (k = өөр өөр түлхүүрийн тоо)
        public void Insert(int key) { _root = Insert(_root, key); }

        private Node Insert(Node n, int key)
        {
            if (n == null) { _total++; return new Node(key); }
            if (key < n.Key) n.Left = Insert(n.Left, key);
            else if (key > n.Key) n.Right = Insert(n.Right, key);
            else { n.Count++; _total++; }
            return n;
        }

        // Түлхүүр хэдэн удаа орсныг буцаана (байхгүй бол 0)
        public int Search(int key)
        {
            Node n = _root;
            while (n != null)
            {
                if (key < n.Key) n = n.Left;
                else if (key > n.Key) n = n.Right;
                else return n.Count;
            }
            return 0;
        }

        // Нэг орлогыг устгана. Байхгүй бол false
        public bool Remove(int key)
        {
            bool removed = false;
            _root = Remove(_root, key, ref removed);
            return removed;
        }

        private Node Remove(Node n, int key, ref bool removed)
        {
            if (n == null) return null;
            if (key < n.Key) n.Left = Remove(n.Left, key, ref removed);
            else if (key > n.Key) n.Right = Remove(n.Right, key, ref removed);
            else
            {
                removed = true;
                _total--;
                if (n.Count > 1) { n.Count--; return n; }
                if (n.Left == null) return n.Right;
                if (n.Right == null) return n.Left;
                Node s = n.Right;
                while (s.Left != null) s = s.Left;
                n.Key = s.Key;
                n.Count = s.Count;
                n.Right = RemoveMin(n.Right);
            }
            return n;
        }

        private Node RemoveMin(Node n)
        {
            if (n.Left == null) return n.Right;
            n.Left = RemoveMin(n.Left);
            return n;
        }

        public int Min()
        {
            if (_root == null) throw new InvalidOperationException("Мод хоосон байна");
            Node n = _root;
            while (n.Left != null) n = n.Left;
            return n.Key;
        }

        public int Max()
        {
            if (_root == null) throw new InvalidOperationException("Мод хоосон байна");
            Node n = _root;
            while (n.Right != null) n = n.Right;
            return n.Key;
        }

        public int DistinctCount { get { return CountNodes(_root); } }

        private int CountNodes(Node n)
        {
            return n == null ? 0 : 1 + CountNodes(n.Left) + CountNodes(n.Right);
        }

        // In-order гүйлт -> эрэмбэлэгдсэн түлхүүр, давтамжийн массив. O(k)
        public void ToSortedArrays(out int[] keys, out int[] counts)
        {
            int d = DistinctCount;
            keys = new int[d];
            counts = new int[d];
            int i = 0;
            Fill(_root, keys, counts, ref i);
        }

        private void Fill(Node n, int[] k, int[] c, ref int i)
        {
            if (n == null) return;
            Fill(n.Left, k, c, ref i);
            k[i] = n.Key; c[i] = n.Count; i++;
            Fill(n.Right, k, c, ref i);
        }

        // p = 0..100 (жишээ нь 50 = медиан). O(k)
        public int Percentile(double p)
        {
            if (_total == 0) throw new InvalidOperationException("Мод хоосон байна");
            if (p < 0 || p > 100) throw new ArgumentOutOfRangeException("p");
            int[] keys, counts;
            ToSortedArrays(out keys, out counts);
            int rank = (int)Math.Ceiling(p / 100.0 * _total);
            if (rank < 1) rank = 1;
            int acc = 0;
            for (int i = 0; i < keys.Length; i++)
            {
                acc += counts[i];
                if (acc >= rank) return keys[i];
            }
            return keys[keys.Length - 1];
        }
    }
}
