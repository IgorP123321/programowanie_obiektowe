using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;

namespace WarehouseSystem
{
    // 7
    public interface IStorable
    {
        string Id { get; }
        double Weight { get; }
    }

    public abstract class InventoryItem : IStorable
    {
        // 3
        public string Id { get; init; }
        public string Name { get; set; }
        public double Weight { get; set; }

        // 2
        protected InventoryItem(string id, string name, double weight)
        {
            Id = id;
            Name = name;
            Weight = weight;
        }

        // 6
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"[{Id}] {Name} - Waga: {Weight} kg");
        }
    }

    // 1, 5
    public class ElectronicItem : InventoryItem
    {
        public int WarrantyMonths { get; set; }

        public ElectronicItem(string id, string name, double weight, int warrantyMonths) 
            : base(id, name, weight)
        {
            WarrantyMonths = warrantyMonths;
        }

        // 6
        public override void DisplayInfo()
        {
            Console.WriteLine($"[Elektronika] [{Id}] {Name} - Waga: {Weight} kg, Gwarancja: {WarrantyMonths} mies.");
        }
    }

    // 9
    public delegate void WarehouseNotification(string message);

    // 8
    public class StorageBox<T> where T : InventoryItem
    {
        private List<T> _items = new();

        // 9
        public event WarehouseNotification OnItemAdded;

        // 3
        public T this[int index]
        {
            get => _items[index];
            set => _items[index] = value;
        }

        public int Count => _items.Count;

        public void Add(T item)
        {
            _items.Add(item);
            OnItemAdded?.Invoke($"Dodano nowy produkt do magazynu: {item.Name}");
        }

        public List<T> GetAll() => _items;

        // 10
        public static StorageBox<T> operator +(StorageBox<T> box1, StorageBox<T> box2)
        {
            var newBox = new StorageBox<T>();
            foreach (var item in box1.GetAll()) newBox.Add(item);
            foreach (var item in box2.GetAll()) newBox.Add(item);
            return newBox;
        }
    }

    // 4
    public static class WarehouseLogger
    {
        public static void LogToConsole(string message)
        {
            Console.WriteLine($"[LOG {DateTime.Now:[HH:mm:ss]}] {message}");
        }
    }

    class Program
    {
        // 11
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== SYSTEM MAGAZYNOWY (C# BACKEND) ===");
            Console.WriteLine();

            StorageBox<InventoryItem> mainWarehouse = new();
            mainWarehouse.OnItemAdded += WarehouseLogger.LogToConsole;

            var item1 = new ElectronicItem("E01", "Laptop Pro", 2.5, 24);
            var item2 = new ElectronicItem("E02", "Smartfon X", 0.2, 12);

            mainWarehouse.Add(item1);
            mainWarehouse.Add(item2);

            Console.WriteLine("\n--- Zawartość magazynu przy użyciu indeksatora ---");
            for (int i = 0; i < mainWarehouse.Count; i++)
            {
                mainWarehouse[i].DisplayInfo();
            }

            StorageBox<InventoryItem> secondaryWarehouse = new();
            secondaryWarehouse.Add(new ElectronicItem("E03", "Monitor 4K", 5.0, 36));

            Console.WriteLine("\n[Łączenie boksów operatororem +]");
            StorageBox<InventoryItem> totalWarehouse = mainWarehouse + secondaryWarehouse;
            Console.WriteLine($"Łączna liczba przedmiotów po złączeniu: {totalWarehouse.Count}");

            Console.WriteLine();
            await ProcessShippingAsync("Paczka_A1");

            Console.WriteLine("\n--- Analiza struktury obiektu przy użyciu Refleksji ---");
            ExecuteReflectedInfo(item1);
        }

        // 11
        static async Task ProcessShippingAsync(string orderId)
        {
            Console.WriteLine($"[Async] Rozpoczęto przetwarzanie wysyłki zamówienia {orderId}...");
            await Task.Delay(2000);
            Console.WriteLine($"[Async] Wysyłka zamówienia {orderId} zakończona sukcesem!");
        }

        // 12
        static void ExecuteReflectedInfo(object obj)
        {
            Type type = obj.GetType();
            Console.WriteLine($"Nazwa klasy: {type.FullName}");
            
            PropertyInfo[] properties = type.GetProperties();
            Console.WriteLine("Właściwości wykryte dynamicznie:");
            foreach (var prop in properties)
            {
                Console.WriteLine($"  - {prop.PropertyType.Name} {prop.Name} = {prop.GetValue(obj)}");
            }
        }
    }
}