using System;

namespace TrafficSim
{
    public class Car
    {
        public int Id;
        public int Direction;
        public int ArrivalStep;
        public Car(int id, int direction, int arrivalStep)
        {
            Id = id; Direction = direction; ArrivalStep = arrivalStep;
        }
    }

    public class PassRecord
    {
        public int CarId;
        public int Direction;
        public int PassStep;
        public int Wait;
        public PassRecord(int carId, int direction, int passStep, int wait)
        {
            CarId = carId; Direction = direction; PassStep = passStep; Wait = wait;
        }
    }

    public enum LightPhase { Green, Yellow }

    // Гэрлэн дохио: нэг удаад ганц чиглэл ногоон, бусад нь улаан.
    // Ногоон -> Шар -> (дараагийн чиглэл) Ногоон ... (Хойд -> Зүүн -> Өмнөд -> Баруун)
    public class TrafficLight
    {
        public int GreenTime { get; private set; }
        public int YellowTime { get; private set; }
        public int GreenDirection { get; private set; }
        public LightPhase Phase { get; private set; }
        public int Remaining { get; private set; }

        public TrafficLight(int greenTime, int yellowTime)
        {
            SetTimes(greenTime, yellowTime);
            Reset();
        }

        public void SetTimes(int greenTime, int yellowTime)
        {
            if (greenTime < 1 || yellowTime < 1)
                throw new ArgumentException("Гэрлийн хугацаа 1-ээс бага байж болохгүй");
            GreenTime = greenTime;
            YellowTime = yellowTime;
        }

        public void Reset()
        {
            GreenDirection = 0;
            Phase = LightPhase.Green;
            Remaining = GreenTime;
        }

        // Үлдсэн хугацааг 1-ээр хасна, дуусвал дараагийн төлөвт шилжинэ
        public void Tick()
        {
            Remaining--;
            if (Remaining > 0) return;
            if (Phase == LightPhase.Green)
            {
                Phase = LightPhase.Yellow;
                Remaining = YellowTime;
            }
            else
            {
                GreenDirection = (GreenDirection + 1) % 4;
                Phase = LightPhase.Green;
                Remaining = GreenTime;
            }
        }

        // Ухаалаг горимд ногоон гэрлийн хугацааг шууд тохируулахад ашиглана
        public void SetRemaining(int remaining)
        {
            if (remaining < 1) throw new ArgumentException("Хугацаа 1-ээс бага байж болохгүй");
            Remaining = remaining;
        }

        public bool CanPass(int dir) { return dir == GreenDirection && Phase == LightPhase.Green; }

        public string ColorOf(int dir)
        {
            if (dir != GreenDirection) return "Улаан";
            return Phase == LightPhase.Green ? "Ногоон" : "Шар";
        }
    }
}
