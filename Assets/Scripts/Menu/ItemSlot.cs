using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSlot
{
    private ItemBase item;

    private int quantity;

    public ItemBase Item { get {return item;} set { item = value; } }
    public int Quantity { get { return quantity; } set { quantity = value; } }

    public ItemSlot(ItemBase newItem, int itemQuantity)
    {
        Item = newItem;
        Quantity = itemQuantity;
    }
}
