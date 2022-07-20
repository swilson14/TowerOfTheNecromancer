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



}
