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

    public override bool Use(Player player)
    {
        if (HPAmount > 0)
        {
            if (player.CurrentHP == player.MaxHp)
            {
                return false;
            }
            player.recoverHP(HPAmount);           
        }
        return true;
    }

}
