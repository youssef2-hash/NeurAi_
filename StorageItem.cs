using System;
using System.Collections.Generic;

namespace Hospital_System
{
    public enum ItemCategory { Furniture, Medical, Cleaning, Food }

    internal class StorageItem
    {
        public string       Name     { get; set; }
        public ItemCategory Category { get; set; }
        public int          Quantity { get; set; }

        public StorageItem(string name, ItemCategory category, int quantity)
        {
            Name     = name;
            Category = category;
            Quantity = quantity;
        }
    }

    internal class InventoryManager
    {
        public List<StorageItem> Items { get; } = new List<StorageItem>();

        public InventoryManager()
        {
            Items.Add(new StorageItem("Blankets",     ItemCategory.Furniture, 25));
            Items.Add(new StorageItem("Pillows",      ItemCategory.Furniture, 15));
            Items.Add(new StorageItem("BedSheets",    ItemCategory.Furniture, 40));
            Items.Add(new StorageItem("Injections",   ItemCategory.Medical,    4));
            Items.Add(new StorageItem("Bandages",     ItemCategory.Medical,  100));
            Items.Add(new StorageItem("Gloves",       ItemCategory.Medical,   80));
            Items.Add(new StorageItem("OxygenMasks",  ItemCategory.Medical,   10));
            Items.Add(new StorageItem("Thermometers", ItemCategory.Medical,    2));
            Items.Add(new StorageItem("Antiseptics",  ItemCategory.Cleaning,  20));
            Items.Add(new StorageItem("Soap",         ItemCategory.Cleaning,  30));
            Items.Add(new StorageItem("Water",        ItemCategory.Food,     200));
            Items.Add(new StorageItem("Juice",        ItemCategory.Food,      50));
        }

        public void DisplayInventory()
        {
            Console.WriteLine("\n=== HOSPITAL STORAGE SYSTEM ===");
            Console.WriteLine($"{"Item",-15} | {"Category",-12} | {"Qty",-6}");
            Console.WriteLine(new string('-', 40));
            foreach (var item in Items)
            {
                if (item.Quantity < 5)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"{item.Name,-15} | {item.Category,-12} | {item.Quantity} (LOW!)");
                    Console.ResetColor();
                }
                else Console.WriteLine($"{item.Name,-15} | {item.Category,-12} | {item.Quantity}");
            }
        }

        public StorageItem SearchItem(string name)
        {
            return Items.Find(i => i.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
