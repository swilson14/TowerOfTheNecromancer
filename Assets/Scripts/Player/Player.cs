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
    const int startingMp = 0;

    public string Name { get { return name; } }

    public int Level { get { return level; } }

    public int currentExp { get; set; }

    public int expToLevel;
    public int CurrentHP { get; set; }
    public int MaxMp { get; set; }


    public int MaxHp
    {
        get { return Mathf.FloorToInt(startingHp + 5 * level) ; }
      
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


    public List<LearnableSpell> LearnableSpells { get; set; }

    public Player(string pName)
    {
        name = pName;
        level = startingLevel;
        MaxMp = startingMp;
        CurrentHP = MaxHp;
        currentExp = 0;
        expToLevel = 0;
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
        int damage = Mathf.Max(1, attacker.Attack - this.Defense);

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


}
