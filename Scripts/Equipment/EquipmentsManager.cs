using Game.Equipment;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentsManager : MonoBehaviour
{
    private GameObject armorFactoryEquipment;
    private GameObject bottomPanel;
    bool IsArmorFactoryActive;

    void Awake()
    {
        armorFactoryEquipment = GameObject.Find("armorFactoryEquipment");
        bottomPanel = GameObject.Find("bottomPanel");
    }

    // Update is called once per frame
    void Update()
    {
        if (armorFactoryEquipment != null)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                IsArmorFactoryActive = !IsArmorFactoryActive;   
                armorFactoryEquipment.SetActive(IsArmorFactoryActive);
                bottomPanel.SetActive(!IsArmorFactoryActive);
            }
        }
    }
}
