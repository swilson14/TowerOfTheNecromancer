using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EquipmentSlot 
{
    Weapon,
    Armour
}

[CreateAssetMenu(fileName = "Item", menuName = "Item/Create new equipment")]
public class Equipment : ItemBase
{
    [SerializeField] int defenseModifier;
    [SerializeField] int attackModifier;
    [SerializeField] int magicPowerModifier;
    [SerializeField] int magicDefenseModifier;

    [SerializeField] EquipmentSlot equipSlot;

    public int DefenseModifier { get { return defenseModifier; } }
    public int AttackModifier { get { return attackModifier; } }
    public int MagicPowerModifier { get { return magicPowerModifier; }  }
    public int MagicDefenseModifier { get { return magicDefenseModifier; } }
    public EquipmentSlot EquipSlot { get { return equipSlot; } }

    public override bool Use(PlayerController player)
    {
        
        player.equipmentManager.Equip(this, player);

        RemoveFromInventory(player);

        return false;
    }


}
