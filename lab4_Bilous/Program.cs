using System;
using System.Collections.Generic;
using System.Linq;

namespace ShopSystem
{
    // Товар
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }

        public override string ToString()
        {
            return $"{Id} | {Name} | {Price:C} | Залишок: {StockQuantity}";
        }
    }

    // сервіс для управління складом 
    public class InventoryManager
    {
        private List<Product> _products = new List<Product>();

        public void AddProduct(string name, decimal price, int qty)
        {
            int newId = _products.Count > 0 ? _products.Max(p => p.Id) + 1 : 1;
            _products.Add(new Product { Id = newId, Name = name, Price = price, StockQuantity = qty });
            Console.WriteLine($"[System] Товар '{name}' успішно додано.");
        }

        public Product GetProduct(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public void ListProducts()
        {
            Console.WriteLine("\n--- Склад магазину ---");
            foreach (var p in _products)
            {
                Console.WriteLine(p);
            }
            Console.WriteLine("----------------------\n");
        }
    }

    // сервіс для каси 
    public class PointOfSale
    {
        private InventoryManager _inventory;

        public PointOfSale(InventoryManager inventory)
        {
            _inventory = inventory;
        }

        public void ProcessSale(int productId, int quantity)
        {
            var product = _inventory.GetProduct(productId);

            if (product == null)
            {
                Console.WriteLine("[Error] Товар не знайдено!");
                return;
            }

            if (product.StockQuantity < quantity)
            {
                Console.WriteLine($"[Error] Недостатньо товару на складі. Доступно: {product.StockQuantity}");
                return;
            }

            // виконання транзакції
            product.StockQuantity -= quantity;
            decimal total = product.Price * quantity;
            
            Console.WriteLine($"[ЧЕК] Продано: {product.Name} x {quantity}. Сума: {total:C}. Дякуємо!");
        }
    }

    // головна програма
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // Для підтримки кирилиці

            // ініціалізація системи
            InventoryManager inventory = new InventoryManager();
            PointOfSale pos = new PointOfSale(inventory);

            // наповнення даними (робота менеджера)
            Console.WriteLine(">>> Панель Менеджера <<<");
            inventory.AddProduct("Молоко", 35.50m, 100);
            inventory.AddProduct("Хліб", 24.00m, 50);
            inventory.AddProduct("Шоколад", 45.00m, 200);
            
            inventory.ListProducts();

            // процес продажу 
            Console.WriteLine(">>> Панель Касира <<<");
            // спроба купити 2 буханки хліба (ID 2)
            pos.ProcessSale(2, 2);
            
            // спроба купити неіснуючий товар
            pos.ProcessSale(99, 1);

            // перевірка залишків після продажу
            inventory.ListProducts();

            Console.ReadKey();
        }
    }
}


