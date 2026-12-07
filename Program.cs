using System;
using System.Globalization;
using System.Threading;

namespace TrafficSim
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            if (args.Length > 0 && args[0] == "test") return Tests.RunAll();
            if (args.Length > 0 && args[0] == "batch") { Batch(args); return 0; }
            Interactive();
            return 0;
        }

        // dotnet run -- batch <seed> <steps> <prob> <green> <yellow>
        private static void Batch(string[] a)
        {
            int seed = a.Length > 1 ? int.Parse(a[1]) : 42;
            int steps = a.Length > 2 ? int.Parse(a[2]) : 100;
            double p = a.Length > 3 ? double.Parse(a[3], CultureInfo.InvariantCulture) : 0.3;
            int g = a.Length > 4 ? int.Parse(a[4]) : 10;
            int y = a.Length > 5 ? int.Parse(a[5]) : 3;
            Simulator s = new Simulator(seed, p, g, y);
            s.SmartMode = a.Length > 6 && a[6] == "1";
            s.Run(steps);
            PrintTable(s);
            PrintReport(s);
        }

        private static void Interactive()
        {
            int seed = 42, green = 10, yellow = 3, total = 100, delay = 200;
            bool smart = false;
            double[] p = { 0.3, 0.3, 0.3, 0.3 };
            Simulator sim = Build(seed, p, green, yellow, smart);

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Замын уулзварын симуляц (алхам: " + sim.Step + "/" + total + ", seed: " + seed + ") ===");
                Console.WriteLine("1. Тохиргоо өөрчлөх");
                Console.WriteLine("2. Эхлүүлэх / Үргэлжлүүлэх (дурын товч дарвал зогсоно)");
                Console.WriteLine("3. Дахин эхлүүлэх (ижил seed)");
                Console.WriteLine("4. Хурдан ажиллуулах (хүлээлтгүй, сүүлийн алхам хүртэл)");
                Console.WriteLine("5. Машин гараар нэмэх");
                Console.WriteLine("6. Төлөв ба тайлан харах");
                Console.WriteLine("7. Тогтмол ба ухаалаг гэрлийг харьцуулах");
                Console.WriteLine("0. Гарах");
                Console.Write("Сонголт: ");
                string c = Console.ReadLine();
                if (c == null || c.Trim() == "0") return;

                if (c.Trim() == "1")
                {
                    seed = ReadInt("Seed", seed, int.MinValue, int.MaxValue);
                    for (int d = 0; d < 4; d++)
                        p[d] = ReadDouble("Ирэх магадлал (" + Simulator.Names[d] + ", 0..1)", p[d]);
                    green = ReadInt("Ногоон гэрлийн хугацаа (с)", green, 1, 1000);
                    yellow = ReadInt("Шар гэрлийн хугацаа (с)", yellow, 1, 1000);
                    smart = ReadInt("Ухаалаг гэрэл (0 = унтраах, 1 = асаах)", smart ? 1 : 0, 0, 1) == 1;
                    total = ReadInt("Нийт алхам", total, 1, 1000000);
                    delay = ReadInt("Алхам хоорондын хүлээлт (мс)", delay, 0, 5000);
                    sim = Build(seed, p, green, yellow, smart);
                    Console.WriteLine("Тохиргоо шинэчлэгдэж, симуляц эхнээс нь эхэллээ.");
                }
                else if (c.Trim() == "2") RunAnimated(sim, total, delay);
                else if (c.Trim() == "3") { sim.Reset(); Console.WriteLine("Симуляц дахин эхэллээ."); }
                else if (c.Trim() == "4") { while (sim.Step < total) sim.DoStep(); PrintTable(sim); PrintReport(sim); }
                else if (c.Trim() == "5")
                {
                    int d = ReadInt("Чиглэл (0=Хойд 1=Зүүн 2=Өмнөд 3=Баруун)", 0, 0, 3);
                    int n = ReadInt("Хэдэн машин", 1, 1, 1000);
                    for (int i = 0; i < n; i++) sim.AddCar(d);
                    Console.WriteLine(n + " машин " + Simulator.Names[d] + " чиглэлд нэмэгдлээ.");
                }
                else if (c.Trim() == "6") { PrintTable(sim); PrintReport(sim); }
                else if (c.Trim() == "7") Compare(seed, p, green, yellow, total);
            }
        }

        private static Simulator Build(int seed, double[] p, int g, int y, bool smart)
        {
            Simulator s = new Simulator(seed, p[0], g, y);
            for (int d = 0; d < 4; d++) s.SetProb(d, p[d]);
            s.SmartMode = smart;
            return s;
        }

        // Ижил seed-ээр тогтмол ба ухаалаг гэрлийг харьцуулна
        private static void Compare(int seed, double[] p, int g, int y, int total)
        {
            Simulator fixedSim = Build(seed, p, g, y, false);
            Simulator smartSim = Build(seed, p, g, y, true);
            fixedSim.Run(total);
            smartSim.Run(total);
            Console.WriteLine();
            Console.WriteLine("=== Харьцуулалт (seed " + seed + ", " + total + " алхам) ===");
            Console.WriteLine("Үзүүлэлт              | Тогтмол | Ухаалаг");
            Console.WriteLine("Нэвтэрсэн машин       | " + fixedSim.TotalPassed().ToString().PadLeft(7) + " | " + smartSim.TotalPassed().ToString().PadLeft(7));
            Console.WriteLine("Хүлээж буй машин      | " + fixedSim.TotalWaiting().ToString().PadLeft(7) + " | " + smartSim.TotalWaiting().ToString().PadLeft(7));
            Console.WriteLine("Дундаж хүлээлт (с)    | " + fixedSim.OverallAvgWait().ToString("F2", CultureInfo.InvariantCulture).PadLeft(7) + " | " + smartSim.OverallAvgWait().ToString("F2", CultureInfo.InvariantCulture).PadLeft(7));
        }

        private static bool KeyPressed()
        {
            try { return Console.KeyAvailable; } catch (Exception) { return false; }
        }

        private static void RunAnimated(Simulator sim, int total, int delay)
        {
            while (sim.Step < total)
            {
                if (KeyPressed())
                {
                    Console.ReadKey(true);
                    Console.WriteLine("-- Зогслоо (2-р сонголтоор үргэлжлүүлнэ) --");
                    return;
                }
                sim.DoStep();
                PrintLine(sim);
                if (delay > 0) Thread.Sleep(delay);
            }
            Console.WriteLine("-- Симуляц дууслаа --");
            PrintTable(sim);
        }

        private static void PrintLine(Simulator s)
        {
            string w = "", p = "";
            for (int d = 0; d < 4; d++) { w += s.Waiting(d) + " "; p += s.Passed[d] + " "; }
            Console.WriteLine("t=" + s.Step.ToString().PadLeft(4) + " | " + Simulator.Names[s.Light.GreenDirection]
                + " " + s.Light.ColorOf(s.Light.GreenDirection) + "(" + s.Light.Remaining + ")"
                + " | Хүлээж: " + w + "| Нэвтэрсэн: " + p);
        }

        private static void PrintTable(Simulator s)
        {
            Console.WriteLine();
            Console.WriteLine("--- Алхам " + s.Step + " | Гэрэл: " + Simulator.Names[s.Light.GreenDirection]
                + " " + s.Light.ColorOf(s.Light.GreenDirection) + " (" + s.Light.Remaining + " с) | Горим: " + (s.SmartMode ? "ухаалаг" : "тогтмол") + " ---");
            Console.WriteLine("Чиглэл   | Гэрэл  | Хүлээж буй | Нэвтэрсэн | Ирсэн | Түгжрэл");
            for (int d = 0; d < 4; d++)
            {
                Console.WriteLine(Simulator.Names[d].PadRight(8) + " | " + s.Light.ColorOf(d).PadRight(6) + " | "
                    + s.Waiting(d).ToString().PadLeft(10) + " | " + s.Passed[d].ToString().PadLeft(9) + " | "
                    + s.Arrived[d].ToString().PadLeft(5) + " | " + Simulator.CongestionLevel(s.Waiting(d), false));
            }
            Console.WriteLine("Уулзвар нийт түгжрэл: " + Simulator.CongestionLevel(s.TotalWaiting(), true)
                + " (хүлээж буй " + s.TotalWaiting() + " машин)");
        }

        // Нэмэлт №9: Статистик, тайлан
        private static void PrintReport(Simulator s)
        {
            Console.WriteLine();
            Console.WriteLine("===== ТАЙЛАН (алхам " + s.Step + ", seed " + s.Seed + ") =====");
            Console.WriteLine("Чиглэл   | Ирсэн | Нэвтэрсэн | Хүлээж буй | Дундаж хүлээлт(с) | Хамгийн урт дараалал");
            int ta = 0, tp = 0, tw = 0;
            for (int d = 0; d < 4; d++)
            {
                Console.WriteLine(Simulator.Names[d].PadRight(8) + " | " + s.Arrived[d].ToString().PadLeft(5) + " | "
                    + s.Passed[d].ToString().PadLeft(9) + " | " + s.Waiting(d).ToString().PadLeft(10) + " | "
                    + s.AvgWait(d).ToString("F2", CultureInfo.InvariantCulture).PadLeft(17) + " | "
                    + s.MaxQueue[d].ToString().PadLeft(8));
                ta += s.Arrived[d]; tp += s.Passed[d]; tw += s.Waiting(d);
            }
            Console.WriteLine("НИЙТ     | " + ta.ToString().PadLeft(5) + " | " + tp.ToString().PadLeft(9) + " | "
                + tw.ToString().PadLeft(10) + " | " + s.OverallAvgWait().ToString("F2", CultureInfo.InvariantCulture).PadLeft(17));
            int b = s.BusiestDirection();
            Console.WriteLine("Хамгийн ачаалалтай чиглэл: " + Simulator.Names[b] + " (" + s.Arrived[b] + " машин ирсэн)");

            if (s.WaitTree.Count > 0)
            {
                Console.WriteLine("Хүлээлтийн хугацаа (BST-ээс): min=" + s.WaitTree.Min() + " | медиан=" + s.WaitTree.Percentile(50)
                    + " | p90=" + s.WaitTree.Percentile(90) + " | max=" + s.WaitTree.Max() + " (с)");
                PrintHistogram(s);
            }
            else Console.WriteLine("Нэвтэрсэн машин байхгүй тул хүлээлтийн статистик алга.");

            PassRecord[] rec = s.Recent.ToArray();
            if (rec.Length > 0)
            {
                Console.WriteLine("Сүүлд нэвтэрсэн машинууд (Linked list):");
                for (int i = 0; i < rec.Length; i++)
                    Console.WriteLine("  машин #" + rec[i].CarId + " " + Simulator.Names[rec[i].Direction]
                        + " t=" + rec[i].PassStep + " хүлээсэн=" + rec[i].Wait + " с");
            }
        }

        private static void PrintHistogram(Simulator s)
        {
            int[] keys, counts;
            s.WaitTree.ToSortedArrays(out keys, out counts);
            int width = 5;
            int buckets = keys[keys.Length - 1] / width + 1;
            int[] bc = new int[buckets];
            for (int i = 0; i < keys.Length; i++) bc[keys[i] / width] += counts[i];
            int mx = 1;
            for (int i = 0; i < buckets; i++) if (bc[i] > mx) mx = bc[i];
            int scale = mx / 40 + 1;
            Console.WriteLine("Хүлээлтийн хуваарилалт:");
            for (int i = 0; i < buckets; i++)
            {
                if (bc[i] == 0) continue;
                Console.WriteLine("  " + (i * width) + "-" + (i * width + width - 1) + " с: " + new string('#', bc[i] / scale + 1) + " " + bc[i]);
            }
        }

        private static int ReadInt(string prompt, int def, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt + " [" + def + "]: ");
                string s = Console.ReadLine();
                if (s == null || s.Trim() == "") return def;
                int v;
                if (int.TryParse(s.Trim(), out v) && v >= min && v <= max) return v;
                Console.WriteLine("Буруу утга. Дахин оролдоно уу.");
            }
        }

        private static double ReadDouble(string prompt, double def)
        {
            while (true)
            {
                Console.Write(prompt + " [" + def.ToString(CultureInfo.InvariantCulture) + "]: ");
                string s = Console.ReadLine();
                if (s == null || s.Trim() == "") return def;
                double v;
                if (double.TryParse(s.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v) && v >= 0.0 && v <= 1.0) return v;
                Console.WriteLine("0-ээс 1-ийн хоорондох тоо оруулна уу.");
            }
        }
    }
}
