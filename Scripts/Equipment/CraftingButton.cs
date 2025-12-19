using Game.Equipment;
using UnityEditor.Build.Content;
using UnityEngine;

public class CraftingButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Item item;
    private GameObject ingredient1;
    private GameObject ingredient2;
    private TMPro.TextMeshProUGUI ingredient1AmmountText;
    private TMPro.TextMeshProUGUI ingredient2AmmountText;
    private ItemList.Items ingredient1Id;
    private ItemList.Items ingredient2Id;
    private int ingredient1Ammount;
    private int ingredient2Ammount;
    public void DisplayCrafting ()
    {
        ingredient1Id = item.crafting.Ingredients[0].Item1;
        ingredient2Id = item.crafting.Ingredients[1].Item1;
        ingredient1Ammount = item.crafting.Ingredients[0].Item2;
        ingredient2Ammount = item.crafting.Ingredients[1].Item2;
        ingredient1AmmountText.text = ingredient1Ammount.ToString();
        ingredient2AmmountText.text = ingredient2Ammount.ToString();
    }
    void Awake()
    {
        item = GetComponent<Item>();
        ingredient1 = GameObject.Find("ingredient1");
        ingredient2 = GameObject.Find("ingredient2");
        ingredient1AmmountText = ingredient1.transform.Find("ammount").GetComponent<TMPro.TextMeshProUGUI>();
        ingredient2AmmountText = ingredient2.transform.Find("ammount").GetComponent<TMPro.TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
