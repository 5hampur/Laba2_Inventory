using System;
using System.Collections.Generic;
using InventorySystem.Items;

namespace InventorySystem
{
    public class Inventory
    {
        private readonly List<Item> _items = new List<Item>();

        public void AddItem(Item item) => _items.Add(item);
        public void Remove(Item item) => _items.Remove(item);

        public void ShowInventory()
        {
            Console.WriteLine("Inventory:");
            foreach (var item in _items)
                Console.WriteLine($"- {item.Name} [{item.State.GetType().Name}]");
        }
    }
}