using InventorySystem.Builders;
using InventorySystem.Items;

namespace InventorySystem.Factories
{
    public interface AbstractItemFactory
    {
        Item CreateItem(string name, int property);
    }







    public class ArmorFactory : AbstractItemFactory
    {
        public Item CreateItem(string name, int defense)
        {
            IItemBuilder builder = new ArmorBuilder();
            builder.SetName(name);
            builder.SetProperty(defense);
            return builder.GetItem();
        }
    }

    public class PotionFactory : AbstractItemFactory
    {
        public Item CreateItem(string name, int healAmount)
        {
            IItemBuilder builder = new PotionBuilder();
            builder.SetName(name);
            builder.SetProperty(healAmount);
            return builder.GetItem();
        }
    }
    
    public class QuestItemFactory : AbstractItemFactory
    {
        public Item CreateItem(string name, int questId)
        {
            IItemBuilder builder = new QuestItemBuilder();
            builder.SetName(name);
            builder.SetProperty(questId);
            return builder.GetItem();
        }
    }

}