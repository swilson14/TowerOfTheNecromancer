using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemType
{
    HealingItem,
    ManaItem,
    Equipment
}

[CreateAssetMenu(fileName = "Item", menuName = "Item/Create new item")]
public class ItemBase : ScriptableObject
{
    [SerializeField] string itemName;
    [SerializeField] string itemDescription;
    [SerializeField] int healAmount;
    [SerializeField] int attack;
    [SerializeField] int defense;
    [SerializeField] int magicPower;
    [SerializeField] int magicDefense;
    [SerializeField] Sprite imageSprite;

    public string Name
    {
        get { return itemName; }
    }

    public string Description
    {
        get { return itemDescription; }
    }

    public int HealAmount
    {
        get { return healAmount; }
    }

    public int Attack
    {
        get { return attack; }
    }
    public int Defense
    {
        get { return defense; }
    }
    public int MagicPower
    {
        get { return magicPower; }
    }
    public int MagicDefense
    {
        get { return magicDefense; }
    }

    public Sprite ImageSprite
    {
        get { return imageSprite; }       
    }






}
