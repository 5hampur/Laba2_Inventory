using System;
using InventorySystem.Items;

namespace InventorySystem
{
    public class Player
    {
        public string Name { get; }
        public Inventory Inventory { get; }

        public Player(string name)
        {
            Name = name;
            Inventory = new Inventory();
        }

        public void EquipItem(Item item)
        {
            Console.WriteLine($"{Name} equipped {item.Name}.");
        }

        public void Heal(int amount)
        {
            Console.WriteLine($"{Name} regained {amount} mana.");
        }
    }
}