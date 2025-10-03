using System;
using System.Collections.Generic;

namespace hwmodul3
{
    // --- Абстракция ---
    public interface IDiscountStrategy
    {
        double ApplyDiscount(double amount);
    }

    // --- Разные типы скидок ---
    public class RegularDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double amount)
        {
            return amount; // нет скидки
        }
    }

    public class SilverDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double amount)
        {
            return amount * 0.9; // 10% скидка
        }
    }

    public class GoldDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double amount)
        {
            return amount * 0.8; // 20% скидка
        }
    }

    // Пример нового типа клиента
    public class PlatinumDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double amount)
        {
            return amount * 0.7; // 30% скидка
        }
    }

    // --- Калькулятор скидок ---
    public class DiscountCalculator
    {
        private readonly IDiscountStrategy _discountStrategy;

        public DiscountCalculator(IDiscountStrategy discountStrategy)
        {
            _discountStrategy = discountStrategy;
        }

        public double Calculate(double amount)
        {
            return _discountStrategy.ApplyDiscount(amount);
        }
    }

    // --- Пример использования ---
    public static class OCPDiscountExample
    {
        public static void Run()
        {
            double amount = 1000;

            var regular = new DiscountCalculator(new RegularDiscount());
            Console.WriteLine($"Regular customer: {regular.Calculate(amount)}");

            var silver = new DiscountCalculator(new SilverDiscount());
            Console.WriteLine($"Silver customer: {silver.Calculate(amount)}");

            var gold = new DiscountCalculator(new GoldDiscount());
            Console.WriteLine($"Gold customer: {gold.Calculate(amount)}");

            var platinum = new DiscountCalculator(new PlatinumDiscount());
            Console.WriteLine($"Platinum customer: {platinum.Calculate(amount)}");
        }
    }
}


