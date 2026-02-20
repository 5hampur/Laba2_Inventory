using InventorySystem.Strategies;
using InventorySystem.States;

namespace InventorySystem.Items
{
    public abstract class Item
    {
        public string Name {get; set;}
        public IUseStrategy UseStrategy {get; set;}
        public IItemState State {get; set;}

        public Item(string name, IUseStrategy useStrategy)
        {
            Name = name;
            UseStrategy = useStrategy;
            State = new NewState();
        }

        public void Use(Player player)
        {
            UseStrategy.Use(this, player);
            State.Handle(this);
        }
    }







    public class Armor : Item
    {
        public int Defense {get; private set;}

        public Armor(string name, int defense): base(name, new EquipStrategy())
        {
            Defense = defense;
        }
    }
    
    public class Weapon : Item
    {
        public int Damage {get; private set;}

        public Weapon(string name, int damage): base(name, new UseWeaponStrategy())
        {
            Damage = damage;
        }
    }

    public class Potion : Item
    {
        public int ManaAmount { get; private set; }

        public Potion(string name, int manaAmount) : base(name, new ConsumeStrategy())
        {
            ManaAmount = manaAmount;
        }
    }

    public class QuestItem : Item
    {
        public int QuestID {get; private set;}

        public QuestItem(string name, int questId): base(name, new QuestStrategy())
        {
            QuestID = questId;
        }
    }
}