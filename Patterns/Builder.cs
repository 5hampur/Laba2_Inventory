using InventorySystem.Items;

namespace InventorySystem.Builders
{
    public interface IItemBuilder
    {
        void SetName(string name);
        void SetProperty(int value);
        Item GetItem();
    }






    public class ArmorBuilder : IItemBuilder
    {
        private string _name = string.Empty;
        private int _defense;

        public void SetName(string name)
        {
            _name = name;
        }

        public void SetProperty(int value)
        {
            _defense = value;
        }

        public Item GetItem()
        {
            new Armor(_name, _defense);
        }
    }

    public class WeaponBuilder : IItemBuilder
    {
        private string _name = string.Empty;
        private int _damage;

        public void SetName(string name)
        {
            _name = name;
        }

        public void SetProperty(int value)
        {
            _damage = value;
        }

        public Item GetItem()
        {
            new Weapon(_name, _damage);
        }
    }

    public class PotionBuilder : IItemBuilder
    {
        private string _name = string.Empty;
        private int _healAmount;

        public void SetName(string name)
        {
            _name = name;
        }

        public void SetProperty(int value)
        {
            _healAmount = value;
        }

        public Item GetItem()
        {
            new Potion(_name, _healAmount);
        }
    }

    public class QuestItemBuilder : IItemBuilder
    {
        private string _name = string.Empty;
        private int _questId;

        public void SetName(string name)
        {
            _name = name;
        }

        public void SetProperty(int questId)
        {
            _questId = questId;
        }
        
        public Item GetItem()
        {
            new QuestItem(_name, _questId);
        }
    }

}