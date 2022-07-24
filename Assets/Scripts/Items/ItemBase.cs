using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemType
{
    HealingItem,
    ManaItem,
    Equipment
}


public class ItemBase : ScriptableObject
{
    [SerializeField] string itemName;
    [SerializeField] string itemDescription;
    [SerializeField] Sprite imageSprite;

    public string Name
    {
        get { return itemName; }
    }

    public string Description
    {
        get { return itemDescription; }
    }

    public Sprite ImageSprite
    {
        get { return imageSprite; }       
    }

    public virtual bool Use(PlayerController player)
    {
        return false;
    }

    public void RemoveFromInventory(PlayerController player)
    {
        ItemSlot itemSlot = player.PlayerInventory.Find(x => x.Item == this);
        if (itemSlot != null)
        {
            itemSlot.Quantity--;
            if (itemSlot.Quantity <= 0)
            {
                player.PlayerInventory.RemoveAt(player.PlayerInventory.FindIndex(x => x.Item == this));
            }
        }
    }


}
