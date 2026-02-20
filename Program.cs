using InventorySystem.Factories;
using InventorySystem.Items;

namespace InventorySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Player hero = new Player("Alexander");

            AbstractItemFactory armorFactory = new ArmorFactory();
            AbstractItemFactory potionFactory = new PotionFactory();
            AbstractItemFactory questFactory = new QuestItemFactory();

            Item armor = armorFactory.CreateItem("iron armor", 200);
            Item potion = potionFactory.CreateItem("mana Recovery Potion", 100);
            Item questItem = questFactory.CreateItem("The Amulet of Kings", 42);

            hero.Inventory.AddItem(armor);
            hero.Inventory.AddItem(potion);
            hero.Inventory.AddItem(questItem);

            hero.Inventory.ShowInventory();

            armor.Use(hero);
            potion.Use(hero);
            questItem.Use(hero);

            hero.Inventory.ShowInventory();
        }
    }
}