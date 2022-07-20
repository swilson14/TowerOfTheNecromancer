using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Item/Create new healing item")]
public class HealingItem : ItemBase
{
    [Header("HP")]
    [SerializeField] int HPAmount;

    [Header("MP")]
    [SerializeField] int MPAmount;

    public override bool Use(PlayerController pc)
    {
        if (HPAmount > 0)
        {
            if (pc.player.CurrentHP == pc.player.MaxHp)
            {
                return false;
            }
            pc.player.recoverHP(HPAmount);
        }
        return true;
    }

}
