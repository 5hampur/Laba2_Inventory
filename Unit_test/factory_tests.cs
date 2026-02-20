using InventorySystem.Factories;
using InventorySystem.Items;
using Xunit;

namespace InventorySystem.Tests
{
    public class FactoriesTests
    {
        [Fact]
        public void ArmorFactory_CreatesArmor()
        {
            AbstractItemFactory factory = new ArmorFactory();
            var armor = factory.CreateItem("Steel Armor", 150) as Armor;

            Assert.NotNull(armor);
            Assert.Equal("Steel Armor", armor.Name);
            Assert.Equal(150, armor.Defense);
        }

        [Fact]
        public void PotionFactory_CreatesPotion()
        {
            AbstractItemFactory factory = new PotionFactory();
            var potion = factory.CreateItem("Mega Potion", 200) as Potion;

            Assert.NotNull(potion);
            Assert.Equal("Mega Potion", potion.Name);
            Assert.Equal(200, potion.ManaAmount);
        }

        [Fact]
        public void QuestItemFactory_CreatesQuestItem()
        {
            AbstractItemFactory factory = new QuestItemFactory();
            var questItem = factory.CreateItem("Golden Key", 7) as QuestItem;

            Assert.NotNull(questItem);
            Assert.Equal("Golden Key", questItem.Name);
            Assert.Equal(7, questItem.QuestID);
        }
    }
}