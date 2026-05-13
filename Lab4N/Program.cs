using System;

namespace AlarmBridge
{
    interface AlarmCImpl
    {
        void Ring();
        void Notify();
    }

    // Конкретна реалізація будильника
    class SimpleAlarmImpl : AlarmCImpl
    {
        public void Ring()
        {
            Console.WriteLine("Будильник дзвонить");
        }

        public void Notify()
        {
            Console.WriteLine("Час прокидатися!");
        }
    }

    abstract class AlarmC
    {
        protected AlarmCImpl alarmImpl;

        public AlarmC(AlarmCImpl alarmImpl)
        {
            this.alarmImpl = alarmImpl;
        }

        public abstract void Start();
        public abstract void Stop();
        public abstract void ToWake();
    }

    class AlarmClock : AlarmC
    {
        public AlarmClock(AlarmCImpl alarmImpl) : base(alarmImpl)
        {
        }

        public override void Start()
        {
            Console.WriteLine("Будильник запущено.");
        }

        public override void Stop()
        {
            Console.WriteLine("Будильник зупинено.");
        }

        public override void ToWake()
        {
            alarmImpl.Ring();
            alarmImpl.Notify();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            AlarmCImpl alarmImpl = new SimpleAlarmImpl();

            AlarmC alarm = new AlarmClock(alarmImpl);

            alarm.Start();

            Console.WriteLine();

            alarm.ToWake();

            Console.WriteLine();

            alarm.Stop();

            Console.ReadKey();
        }
    }
}