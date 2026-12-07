using System;

namespace TrafficSim
{
    // Өөрийн хөнгөн тестийн орчин. Ажиллуулах: dotnet run -- test
    public static class Tests
    {
        private static int _pass, _fail;

        private static void Check(string name, bool ok)
        {
            if (ok) { _pass++; Console.WriteLine("  [OK]   " + name); }
            else { _fail++; Console.WriteLine("  [FAIL] " + name); }
        }

        private static bool Throws<E>(Action a) where E : Exception
        {
            try { a(); }
            catch (E) { return true; }
            catch (Exception) { return false; }
            return false;
        }

        private static bool SameArray(int[] a, int[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            return true;
        }

        public static int RunAll()
        {
            _pass = 0; _fail = 0;
            TestQueue();
            TestLinkedList();
            TestBst();
            TestSimulation();
            Console.WriteLine();
            Console.WriteLine("Нийт: " + (_pass + _fail) + "  Амжилттай: " + _pass + "  Алдаатай: " + _fail);
            return _fail == 0 ? 0 : 1;
        }

        private static void TestQueue()
        {
            Console.WriteLine("CircularQueue:");
            Check("Q1 Хоосон дарааллаас Dequeue -> алдаа", Throws<InvalidOperationException>(() => new CircularQueue<int>().Dequeue()));
            Check("Q2 Хоосон дарааллаас Peek -> алдаа", Throws<InvalidOperationException>(() => new CircularQueue<int>().Peek()));

            CircularQueue<int> q = new CircularQueue<int>(4);
            q.Enqueue(1); q.Enqueue(2); q.Enqueue(3);
            Check("Q3 FIFO дараалал", q.Dequeue() == 1 && q.Dequeue() == 2 && q.Dequeue() == 3 && q.IsEmpty);

            q = new CircularQueue<int>(4);
            for (int i = 1; i <= 4; i++) q.Enqueue(i);
            q.Dequeue(); q.Dequeue();
            q.Enqueue(5); q.Enqueue(6);   // head тойрон эргэнэ
            int[] got = new int[4];
            for (int i = 0; i < 4; i++) got[i] = q.Dequeue();
            Check("Q4 Wrap-around (тойрох) зөв, багтаамж өөрчлөгдөөгүй", SameArray(got, new int[] { 3, 4, 5, 6 }) && q.Capacity == 4);

            q = new CircularQueue<int>(2);
            for (int i = 1; i <= 5; i++) q.Enqueue(i);
            bool order = true;
            for (int i = 1; i <= 5; i++) if (q.Dequeue() != i) order = false;
            Check("Q5 Дүүрсэн массив томрох, дараалал хадгалагдах", order);

            q = new CircularQueue<int>(3);
            q.Enqueue(7);
            Check("Q6 Peek устгахгүй", q.Peek() == 7 && q.Count == 1);
            q.Clear();
            q.Enqueue(9);
            Check("Q7 Clear хийсний дараа дахин ашиглах", q.Count == 1 && q.Dequeue() == 9);
            Check("Q8 Буруу багтаамж -> алдаа", Throws<ArgumentException>(() => new CircularQueue<int>(0)));
        }

        private static void TestLinkedList()
        {
            Console.WriteLine("SinglyLinkedList:");
            Check("L1 Хоосноос RemoveFirst -> алдаа", Throws<InvalidOperationException>(() => new SinglyLinkedList<int>().RemoveFirst()));
            Check("L2 Хоосноос RemoveLast -> алдаа", Throws<InvalidOperationException>(() => new SinglyLinkedList<int>().RemoveLast()));

            SinglyLinkedList<int> l = new SinglyLinkedList<int>();
            l.AddLast(1); l.AddLast(2); l.AddFirst(0);
            Check("L3 AddFirst/AddLast дараалал", SameArray(l.ToArray(), new int[] { 0, 1, 2 }));

            l.Remove(1);
            Check("L4 Дундаас устгах", SameArray(l.ToArray(), new int[] { 0, 2 }));
            l.Remove(2);
            l.AddLast(9);
            Check("L5 Сүүлийг устгаад AddLast хийхэд tail зөв", SameArray(l.ToArray(), new int[] { 0, 9 }));
            Check("L6 Байхгүй элемент устгах -> false", !l.Remove(100));
            Check("L7 Contains", l.Contains(9) && !l.Contains(5));

            SinglyLinkedList<int> d = new SinglyLinkedList<int>();
            d.AddLast(5); d.AddLast(5); d.AddLast(3);
            d.Remove(5);
            Check("L8 Давхардсан утгаас эхнийг л устгана", SameArray(d.ToArray(), new int[] { 5, 3 }));

            d.Sort((a, b) => a.CompareTo(b));
            Check("L9 Sort", SameArray(d.ToArray(), new int[] { 3, 5 }));

            SinglyLinkedList<int> one = new SinglyLinkedList<int>();
            one.AddFirst(1);
            int v = one.RemoveLast();
            one.AddLast(2);
            Check("L10 1 элементтэй жагсаалтаас RemoveLast, дахин нэмэх", v == 1 && SameArray(one.ToArray(), new int[] { 2 }));
        }

        private static void TestBst()
        {
            Console.WriteLine("WaitTimeBst:");
            WaitTimeBst t = new WaitTimeBst();
            Check("B1 Хоосноос устгах -> false", !t.Remove(5));
            Check("B2 Хоосон модны Min -> алдаа", Throws<InvalidOperationException>(() => new WaitTimeBst().Min()));
            Check("B3 Байхгүй түлхүүр хайх -> 0", t.Search(42) == 0);

            t.Insert(5); t.Insert(5); t.Insert(5);
            Check("B4 Давхардсан түлхүүр Count++ (зангилаа нэмэгдэхгүй)", t.Search(5) == 3 && t.Count == 3 && t.DistinctCount == 1);
            t.Remove(5);
            Check("B5 Давхардсаны нэгийг устгахад Count--", t.Search(5) == 2 && t.Count == 2);

            t = new WaitTimeBst();
            int[] vals = { 5, 3, 8, 2, 4, 7, 9 };
            for (int i = 0; i < vals.Length; i++) t.Insert(vals[i]);
            t.Remove(5); // 2 хүүхэдтэй үндэс
            int[] k, c;
            t.ToSortedArrays(out k, out c);
            Check("B6 2 хүүхэдтэй зангилаа устгах, in-order эрэмбэтэй", SameArray(k, new int[] { 2, 3, 4, 7, 8, 9 }) && t.Count == 6);
            Check("B7 Min/Max", t.Min() == 2 && t.Max() == 9);

            t = new WaitTimeBst();
            for (int i = 1; i <= 5; i++) t.Insert(i);
            Check("B8 Медиан/Percentile", t.Percentile(50) == 3 && t.Percentile(100) == 5);
            Check("B9 Хоосон модны Percentile -> алдаа", Throws<InvalidOperationException>(() => new WaitTimeBst().Percentile(50)));
        }

        private static void TestSimulation()
        {
            Console.WriteLine("Simulation:");
            Simulator a = new Simulator(42, 0.3, 10, 3);
            Simulator b = new Simulator(42, 0.3, 10, 3);
            a.Run(100); b.Run(100);
            bool same = true;
            for (int d = 0; d < 4; d++)
                if (a.Passed[d] != b.Passed[d] || a.Waiting(d) != b.Waiting(d) || a.Arrived[d] != b.Arrived[d]) same = false;
            Check("S1 Ижил seed -> ижил үр дүн", same);

            a.Reset(); a.Run(100);
            bool again = true;
            for (int d = 0; d < 4; d++)
                if (a.Passed[d] != b.Passed[d] || a.Waiting(d) != b.Waiting(d)) again = false;
            Check("S2 Reset хийж дахин ажиллуулахад үр дүн ижил", again);

            bool inv = true;
            for (int d = 0; d < 4; d++)
                if (a.Arrived[d] != a.Passed[d] + a.Waiting(d)) inv = false;
            Check("S3 Ирсэн = Нэвтэрсэн + Хүлээж буй", inv);
            Check("S4 BST дахь тоо = нийт нэвтэрсэн", a.WaitTree.Count == a.Passed[0] + a.Passed[1] + a.Passed[2] + a.Passed[3]);

            TrafficLight light = new TrafficLight(2, 1);
            light.Tick(); light.Tick();
            bool yellow = light.Phase == LightPhase.Yellow && light.GreenDirection == 0;
            light.Tick();
            Check("S5 Гэрэл: Ногоон -> Шар -> дараагийн чиглэл ногоон", yellow && light.Phase == LightPhase.Green && light.GreenDirection == 1);

            Simulator z = new Simulator(1, 0.0, 5, 2);
            z.Run(50);
            Check("S6 Магадлал 0 бол машин ирэхгүй", z.Arrived[0] + z.Arrived[1] + z.Arrived[2] + z.Arrived[3] == 0);

            Simulator all = new Simulator(1, 1.0, 5, 2);
            all.Run(20);
            Check("S7 Магадлал 1 бол алхам бүр 4 машин ирнэ", all.Arrived[0] == 20 && all.Arrived[3] == 20);
            Check("S8 Буруу магадлал -> алдаа", Throws<ArgumentException>(() => all.SetProb(0, 1.5)));

            // Ухаалаг гэрэл (нэмэлт №1)
            Simulator longQ = new Simulator(1, 0.0, 5, 2);
            longQ.SmartMode = true;
            for (int i = 0; i < 20; i++) longQ.AddCar(1);
            longQ.Run(7);
            Check("S9 Ухаалаг: урт дараалалтай чиглэлд ногоон удаан (20 с)", longQ.Light.GreenDirection == 1 && longQ.Light.Phase == LightPhase.Green && longQ.Light.Remaining == 20);

            Simulator emptyQ = new Simulator(1, 0.0, 9, 2);
            emptyQ.SmartMode = true;
            emptyQ.Run(11);
            Check("S10 Ухаалаг: хоосон дараалалд ногоон хамгийн бага (5 с)", emptyQ.Light.GreenDirection == 1 && emptyQ.Light.Remaining == 5);

            Simulator off = new Simulator(1, 0.0, 9, 2);
            off.Run(11);
            Check("S11 Ухаалаг унтраалттай үед хугацаа тогтмол (9 с)", off.Light.Remaining == 9);
        }
    }
}
