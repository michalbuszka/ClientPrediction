using NUnit.Framework;
using System.Collections.Generic;

namespace Game.Equipment
{
    public class Crafting
    {
        public ItemList.Items Item { get; set; }
        private (ItemList.Items, int)[] ingredients = new (ItemList.Items, int)[2];
        public (ItemList.Items, int)[] Ingredients { get { return ingredients; } }
        public void SetCrafting(params (ItemList.Items, int)[] ingredients)
        {
            for (int i = 0; i < ingredients.Length; i++)
            {
                this.ingredients[i] = ingredients[i];
            }
        }
    }
}
