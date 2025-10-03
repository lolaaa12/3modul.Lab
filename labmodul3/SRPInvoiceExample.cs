using System;
using System.Collections.Generic;

namespace hwmodul3
{
    // --- Модель данных ---
    public class Item
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public Item(string name, double price)
        {
            Name = name;
            Price = price;
        }
    }

    // 1. Класс Invoice отвечает только за данные счета-фактуры
    public class Invoice
    {
        public int Id { get; set; }
        public List<Item> Items { get; set; }
        public double TaxRate { get; set; }

        public Invoice(int id, double taxRate)
        {
            Id = id;
            TaxRate = taxRate;
            Items = new List<Item>();
        }
    }

    // 2. Калькулятор стоимости — отвечает только за расчёт суммы
    public class InvoiceCalculator
    {
        public double CalculateTotal(Invoice invoice)
        {
            double subTotal = 0;
            foreach (var item in invoice.Items)
            {
                subTotal += item.Price;
            }
            return subTotal + (subTotal * invoice.TaxRate);
        }
    }

    // 3. Репозиторий — отвечает только за сохранение в базу данных
    public class InvoiceRepository
    {
        public void SaveToDatabase(Invoice invoice)
        {
            // Здесь была бы логика сохранения в БД
            Console.WriteLine($"Invoice #{invoice.Id} saved to database.");
        }
    }

    // 4. Пример запуска
    public static class SRPInvoiceExample
    {
        public static void Run()
        {
            // Создаём счёт-фактуру
            var invoice = new Invoice(1, 0.2); // Налог 20%
            invoice.Items.Add(new Item("Laptop", 1000));
            invoice.Items.Add(new Item("Mouse", 50));

            // Расчёт суммы
            var calculator = new InvoiceCalculator();
            double total = calculator.CalculateTotal(invoice);
            Console.WriteLine($"Total amount (with tax): {total}");

            // Сохранение
            var repository = new InvoiceRepository();
            repository.SaveToDatabase(invoice);
        }
    }
}
