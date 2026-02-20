using InventorySystem.Items;
using Xunit;

namespace InventorySystem.Tests
{
    public class InventoryTests
    {
        [Fact]
        public void AddItem_ItemIsAdded()
        {
            var inventory = new Inventory();
            var potion = new Potion("Potion", 20);

            inventory.AddItem(potion);

            Assert.Contains(potion, inventory.GetType()
                .GetField("_items", System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance)
                .GetValue(inventory) as System.Collections.Generic.List<Item>);
        }

        [Fact]
        public void RemoveItem_ItemIsRemoved()
        {
            var inventory = new Inventory();
            var potion = new Potion("Potion", 20);

            inventory.AddItem(potion);
            inventory.Remove(potion);

            Assert.DoesNotContain(potion, inventory.GetType()
                .GetField("_items", System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance)
                .GetValue(inventory) as System.Collections.Generic.List<Item>);
        }
    }
}