using System;

namespace TrafficSim
{
    public class Simulator
    {
        public const int Dirs = 4;
        public static readonly string[] Names = { "Хойд", "Зүүн", "Өмнөд", "Баруун" };
        private const int RecentLimit = 10;

        public int Seed { get; private set; }
        public int Step { get; private set; }
        public int PassPerStep = 1;

        // Нэмэлт №1: Ухаалаг гэрлэн дохио
        public bool SmartMode = false;
        public int MinGreen = 5;
        public int MaxGreen = 30;
        public double[] Prob = new double[Dirs];
        public TrafficLight Light;

        // Статистик
        public int[] Arrived = new int[Dirs];
        public int[] Passed = new int[Dirs];
        public int[] TotalWait = new int[Dirs];
        public int[] MaxQueue = new int[Dirs];
        public WaitTimeBst WaitTree;                       // BST: хүлээлтийн хугацааны давтамж
        public SinglyLinkedList<PassRecord> Recent;        // Linked list: сүүлд нэвтэрсэн 10 машин

        private CircularQueue<Car>[] _queues = new CircularQueue<Car>[Dirs];
        private Random _rnd;
        private int _nextId;

        public Simulator(int seed, double prob, int greenTime, int yellowTime)
        {
            Seed = seed;
            for (int d = 0; d < Dirs; d++) Prob[d] = prob;
            Light = new TrafficLight(greenTime, yellowTime);
            Reset();
        }

        public void SetProb(int dir, double p)
        {
            if (p < 0.0 || p > 1.0) throw new ArgumentException("Магадлал 0..1 хооронд байна");
            Prob[dir] = p;
        }

        public void SetSeed(int seed) { Seed = seed; }

        // Симуляцыг эхнээс нь (ижил seed-ээр) дахин эхлүүлнэ
        public void Reset()
        {
            _rnd = new Random(Seed);
            Step = 0;
            _nextId = 1;
            Light.Reset();
            for (int d = 0; d < Dirs; d++)
            {
                _queues[d] = new CircularQueue<Car>(4);
                Arrived[d] = 0; Passed[d] = 0; TotalWait[d] = 0; MaxQueue[d] = 0;
            }
            WaitTree = new WaitTimeBst();
            Recent = new SinglyLinkedList<PassRecord>();
        }

        public int Waiting(int dir) { return _queues[dir].Count; }

        public int TotalWaiting()
        {
            int s = 0;
            for (int d = 0; d < Dirs; d++) s += _queues[d].Count;
            return s;
        }

        // Гараар машин нэмэх (санамсаргүй тоо зарцуулахгүй -> seed-ийн давтагдах чанар алдагдахгүй)
        public void AddCar(int dir)
        {
            _queues[dir].Enqueue(new Car(_nextId++, dir, Step));
            Arrived[dir]++;
            if (_queues[dir].Count > MaxQueue[dir]) MaxQueue[dir] = _queues[dir].Count;
        }

        // Нэг алхам = 1 секунд. 4 үйлдэл ээлжлэн:
        public void DoStep()
        {
            Step++;
            // 1) Чиглэл бүрт машин ирэх эсэхийг шийднэ
            for (int d = 0; d < Dirs; d++)
                if (_rnd.NextDouble() < Prob[d]) AddCar(d);
            // 2) Гэрлийн хугацааг 1-ээр хасна
            LightPhase prevPhase = Light.Phase;
            Light.Tick();
            // Ухаалаг горим: шинэ ногоон эхлэхэд дарааллын уртаар хугацааг тохируулна
            if (SmartMode && prevPhase == LightPhase.Yellow && Light.Phase == LightPhase.Green)
            {
                int d = _queues[Light.GreenDirection].Count;
                if (d < MinGreen) d = MinGreen;
                if (d > MaxGreen) d = MaxGreen;
                Light.SetRemaining(d);
            }
            // 3) Ногоон чиглэлээс машин нэвтрүүлнэ
            PassCars();
            // 4) Статистик шинэчилнэ
            UpdateStats();
        }

        public void Run(int steps)
        {
            for (int i = 0; i < steps; i++) DoStep();
        }

        private void PassCars()
        {
            if (Light.Phase != LightPhase.Green) return;
            int g = Light.GreenDirection;
            for (int k = 0; k < PassPerStep && !_queues[g].IsEmpty; k++)
            {
                Car c = _queues[g].Dequeue();
                int wait = Step - c.ArrivalStep;
                Passed[g]++;
                TotalWait[g] += wait;
                WaitTree.Insert(wait);
                Recent.AddLast(new PassRecord(c.Id, g, Step, wait));
                if (Recent.Count > RecentLimit) Recent.RemoveFirst();
            }
        }

        private void UpdateStats()
        {
            for (int d = 0; d < Dirs; d++)
                if (_queues[d].Count > MaxQueue[d]) MaxQueue[d] = _queues[d].Count;
        }

        // ---------- Тайлангийн функцууд ----------
        public double AvgWait(int dir)
        {
            return Passed[dir] == 0 ? 0.0 : (double)TotalWait[dir] / Passed[dir];
        }

        public int TotalPassed()
        {
            int s = 0;
            for (int d = 0; d < Dirs; d++) s += Passed[d];
            return s;
        }

        public double OverallAvgWait()
        {
            int p = 0, w = 0;
            for (int d = 0; d < Dirs; d++) { p += Passed[d]; w += TotalWait[d]; }
            return p == 0 ? 0.0 : (double)w / p;
        }

        // Хамгийн их машин ирсэн чиглэл (тэнцвэл эхнийх)
        public int BusiestDirection()
        {
            int best = 0;
            for (int d = 1; d < Dirs; d++) if (Arrived[d] > Arrived[best]) best = d;
            return best;
        }

        // Нэмэлт №4: түгжрэлийн түвшин
        public static string CongestionLevel(int queueLength, bool wholeJunction)
        {
            int low = wholeJunction ? 10 : 5;
            int mid = wholeJunction ? 25 : 12;
            if (queueLength < low) return "Бага";
            if (queueLength < mid) return "Дунд";
            return "Их";
        }
    }
}
