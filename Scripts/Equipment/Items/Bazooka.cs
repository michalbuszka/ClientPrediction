using System.Diagnostics;

namespace Game.Equipment.Items
{
    public class Bazooka : Item
    {
        public Bazooka() : base(ItemList.Items.Bazooka, "Bazooka", "Prefabs/Equipment/Items/itemik")
        {
            crafting = new Crafting();
            this.crafting.SetCrafting((ItemList.Items.Bazooka, 10), (ItemList.Items.Bazooka, 1));
        }
    }
}