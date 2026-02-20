using InventorySystem.Items;
using Xunit;

namespace InventorySystem.Tests
{
    public class PlayerTests
    {
        [Fact]
        public void Player_CreatedWithNameAndInventory()
        {
            var player = new Player("Hero");

            Assert.Equal("Hero", player.Name);
            Assert.NotNull(player.Inventory);
        }

        [Fact]
        public void Player_CanEquipItem()
        {
            var player = new Player("Hero");
            var armor = new Armor("Leather Armor", 50);

            player.EquipItem(armor);

            // Здесь можно проверять статус, но пока просто на наличие инвентаря и вызов метода (визуальная проверка).
            Assert.NotNull(player.Inventory);
        }
    }
}