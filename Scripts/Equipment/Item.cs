using UnityEngine;

namespace Game.Equipment
{
    public abstract class Item : MonoBehaviour
    {
        public ItemList.Items ItemId { get; set; }
        public Crafting crafting { get; set; }
        public string ItemName { get; set; }  
        public string prefabPath { get; set; }
        public Item(ItemList.Items itemId, string itemName, string prefabPath) 
        {
            this.ItemId = itemId;
            this.ItemName = itemName;
            this.prefabPath = prefabPath;
        }
    }
}