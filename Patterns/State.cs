using InventorySystem.Items;

namespace InventorySystem.States
{
    public interface IItemState
    {
        void Handle(Item item);
    }




    public class NewState : IItemState
    {
        public void Handle(Item item)
        {
            Console.WriteLine($"{item.Name} the item is in use and its condition has changed.");
            item.State = new UsedState();
        }
    }

    public class UsedState : IItemState
    {
        public void Handle(Item item)
        {
            Console.WriteLine($"{item.Name} was already in use.");
        }
    }
}