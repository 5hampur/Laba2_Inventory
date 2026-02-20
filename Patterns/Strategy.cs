using InventorySystem.Items;

namespace InventorySystem.Strategies
{
    public interface IUseStrategy
    {
        void Use(Item item, Player player);
    }



    public class EquipStrategy : IUseStrategy
    {
        public void Use(Item item, Player player)
        {
            Console.WriteLine($"{player.Name} equip {item.Name}.");
            player.EquipItem(item);
        }
    }

    public class UseWeaponStrategy : IUseStrategy
    {
        public void Use(Item item, Player player)
        {
            Console.WriteLine($"{player.Name} use weapon {item.Name}.");
            player.EquipItem(item);
        }
    }

    public class ConsumeStrategy : IUseStrategy
    {
        public void Use(Item item, Player player)
        {
            if (item is Potion potion)
            {
                Console.WriteLine($"{player.Name} drank {potion.Name} and recovered {potion.ManaAmount} mana.");
                player.Heal(potion.ManaAmount);
                player.Inventory.Remove(item);
            }
        }
    }

    public class QuestStrategy : IUseStrategy
    {
        public void Use(Item item, Player player)
        {
            if (item is Potion potion)
            {
                Console.WriteLine($"{player.Name} use {item.Name}");
                player.Heal(potion.ManaAmount);
                player.Inventory.Remove(item);
            }
        }
    }
}