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
    public int MaxHp { get; set; }
    public int MaxMp { get; set; }
    public int Attack { get; set; }
    public int Defense { get; set; }
    public int MagicPower { get; set; }
    public int MagicDefense { get; set; }
    public int Speed { get; set; }
    public List<LearnableSpell> LearnableSpells { get; set; }



    public Player(string pName)
    {
        name = pName;
        level = startingLevel;
        MaxHp = startingHp;
        Attack = startingAttack;
        Defense = startingDefense;
        MagicPower = startingMagicPower;
        MagicDefense = startingMagicDefense;
        Speed = startingSpeed;
        MaxMp = startingMp;
        CurrentHP = MaxHp;
        currentExp = 0;
        expToLevel = (int)Mathf.Floor(Level * Level * 5 * 0.75f);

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

}
