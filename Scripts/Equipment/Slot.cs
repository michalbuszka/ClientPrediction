using Game.Equipment;
using Game.Equipment.Items;
using System.Globalization;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Slot : MonoBehaviour, IDropHandler
{
    public int EquipmentIndex;
    public Item item;
    public int itemAmmount;
    public void OnDrop(PointerEventData eventData)
    {
        GameObject item = eventData.pointerDrag.gameObject;
        if (item != null)
        {
            item.transform.SetParent(transform);
            item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start ()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
