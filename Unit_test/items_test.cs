using InventorySystem.Items;
using Xunit;

namespace InventorySystem.Tests
{
    public class ItemsTests
    {
        [Fact]
        public void Weapon_CreatedCorrectly()
        {
            var weapon = new Weapon("Excalibur", 100);
            
            Assert.Equal("Excalibur", weapon.Name);
            Assert.Equal(100, weapon.Damage);
            Assert.NotNull(weapon.UseStrategy);
        }

        [Fact]
        public void Armor_CreatedCorrectly()
        {
            var armor = new Armor("Dragon Armor", 200);
            
            Assert.Equal("Dragon Armor", armor.Name);
            Assert.Equal(200, armor.Defense);
            Assert.NotNull(armor.UseStrategy);
        }

        [Fact]
        public void Potion_CreatedCorrectly()
        {
            var potion = new Potion("Mana Potion", 50);
            
            Assert.Equal("Mana Potion", potion.Name);
            Assert.Equal(50, potion.ManaAmount);
            Assert.NotNull(potion.UseStrategy);
        }

        [Fact]
        public void QuestItem_CreatedCorrectly()
        {
            var questItem = new QuestItem("Ancient Scroll", 42);
            
            Assert.Equal("Ancient Scroll", questItem.Name);
            Assert.Equal(42, questItem.QuestID);
            Assert.NotNull(questItem.UseStrategy);
        }
    }
}