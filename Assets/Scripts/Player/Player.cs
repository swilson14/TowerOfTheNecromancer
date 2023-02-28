using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player
{



    int level;
    string name;
    const int startingLevel = 1;
    const int startingHp = 10;
    const int startingAttack = 5;
    const int startingDefense = 5;
    const int startingMagicPower = 0;
    const int startingMagicDefense = 5;
    const int startingSpeed = 5;
    const int startingMp = 2;

    const int WeaponSlot = 0;
    const int ArmourSlot = 1;

    public string Name { get { return name; } }

    public int Level { get { return level; } }

    public int currentExp { get; set; }

    public int expToLevel;
    public int CurrentHP { get; set; }

    public int CurrentMP { get; set; }

    public int MaxHp
    {
        get { return Mathf.FloorToInt(startingHp + 5 * level) ; }
      
    }

    public int MaxMp
    {
        get { return Mathf.FloorToInt(startingMp * level); }

    }


    public int Attack
    {
        get { return startingAttack + level; }
    }

    public int Defense
    {
        get { return startingDefense + level; }
    }

    public int MagicPower
    {
        get { return startingMagicPower + level; }
    }

    public int MagicDefense
    {
        get { return startingMagicDefense + level ; }
    }

    public int Speed
    {
        get { return startingSpeed + level; }
    }

    private EquipmentManager equipmentManager;

    public List<LearnableSpell> LearnableSpells { get; set; }

    public Player(string pName, EquipmentManager pcEquipmentManager)
    {
        name = pName;
        level = startingLevel;
        CurrentHP = MaxHp;
        CurrentMP = MaxMp;
        currentExp = 0;
        expToLevel = 0;
        equipmentManager = pcEquipmentManager;
    }

    public int GetExpForLevel(int level)
    {
        if (level == 1)
        {
            return 0;
        }
        return (int) Mathf.Floor(level * level * 5 * 0.5f);
    }

    public bool TakeDamage(Monster attacker)
    {
        int damage = Mathf.Max(1, attacker.Attack - GetModifiedDefense());

        CurrentHP -= damage;
        if (CurrentHP <= 0)
        {
            CurrentHP = 0;
            return true;

        }
        return false;
    }

    public void recoverHP(int amount)
    {
        CurrentHP = Mathf.Clamp(CurrentHP + amount,0,MaxHp);
    }


    public bool CheckForLevelUp()
    {
        if (currentExp >= GetExpForLevel(Level+1))
        {
            level++;
            return true;
        }
        return false;
    }

    public int GetModifiedAttack()
    {
        int result = Attack + equipmentManager.currentEquipment[WeaponSlot].AttackModifier;

        return result;
    }

    public int GetModifiedDefense()
    {
        int result = Defense + equipmentManager.currentEquipment[WeaponSlot].DefenseModifier;

        return result;
    }

}
