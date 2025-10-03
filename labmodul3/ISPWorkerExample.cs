using System;

namespace hwmodul3
{
    // --- Специализированные интерфейсы ---
    public interface IWorkable
    {
        void Work();
    }

    public interface IEatable
    {
        void Eat();
    }

    public interface ISleepable
    {
        void Sleep();
    }

    // --- Человек реализует все ---
    public class HumanWorker : IWorkable, IEatable, ISleepable
    {
        public void Work()
        {
            Console.WriteLine("Human is working...");
        }

        public void Eat()
        {
            Console.WriteLine("Human is eating...");
        }

        public void Sleep()
        {
            Console.WriteLine("Human is sleeping...");
        }
    }

    // --- Робот реализует только то, что нужно ---
    public class RobotWorker : IWorkable
    {
        public void Work()
        {
            Console.WriteLine("Robot is working...");
        }
    }

    // --- Пример использования ---
    public static class ISPWorkerExample
    {
        public static void Run()
        {
            Console.WriteLine("--- Human Worker ---");
            HumanWorker human = new HumanWorker();
            human.Work();
            human.Eat();
            human.Sleep();

            Console.WriteLine("\n--- Robot Worker ---");
            RobotWorker robot = new RobotWorker();
            robot.Work();
        }
    }
}

