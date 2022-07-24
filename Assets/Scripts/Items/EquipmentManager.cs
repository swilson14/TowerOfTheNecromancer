using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    public Equipment[] currentEquipment;

    private void Awake()
    {
        int numSlots = Enum.GetValues(typeof(EquipmentSlot)).Length;
        currentEquipment = new Equipment[numSlots];
    }

    public void Equip(Equipment item, PlayerController player)
    {
        int slotIndex = (int)item.EquipSlot;
        ItemSlot itemSlot = player.PlayerInventory.Find(x => x.Item == this);
        if (currentEquipment[slotIndex] != null)
        {

            if (itemSlot != null)
            {
                itemSlot.Quantity++;
            }
            else
            {
                itemSlot = new ItemSlot();
                itemSlot.Item = currentEquipment[slotIndex];
                itemSlot.Quantity = 1;
                player.PlayerInventory.Add(itemSlot);
            }
        }

        currentEquipment[slotIndex] = item;
    }


}