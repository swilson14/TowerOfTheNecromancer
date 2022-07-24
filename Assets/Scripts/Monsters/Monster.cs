using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Monster
{
    public MonsterBase monsterBase { get; set; }
    public int level { get; set; }

    public int CurrentHP { get; set; }

    public List<Spell> Spells { get; set; }

    public Monster(MonsterBase mBase, int mLevel)
    {
        monsterBase = mBase;
        level = mLevel;
        CurrentHP = MaxHp;

        // Generate spells
        Spells = new List<Spell>();
        foreach (var spell in monsterBase.LearnableSpells)
        {
            if (spell.Level <= level)
            {
                Spells.Add(new Spell(spell.SBase));
            }
        }
    }

    public int MaxHp
    {
        get { return Mathf.FloorToInt((monsterBase.MaxHp * level) / 2f) + 5; }
    }

    public int Attack 
    {
        get { return Mathf.FloorToInt((monsterBase.Attack * level) / 2f) + 1; }
    }

    public int Defense
    {
        get { return Mathf.FloorToInt((monsterBase.Defense * level) / 2f) + 1; }
    }

    public int MagicPower
    {
        get { return Mathf.FloorToInt((monsterBase.MagicPower * level) / 2f) + 1; }
    }

    public int MagicDefense
    {
        get { return Mathf.FloorToInt((monsterBase.MagicDefense * level) / 2f) + 1; }
    }

    public int Speed
    {
        get { return Mathf.FloorToInt((monsterBase.Speed * level) / 2f) + 1; }
    }

    public bool TakeDamage(Player attacker)
    {
        int damage = Mathf.Max(1, attacker.GetModifiedAttack() - this.Defense);

        CurrentHP -= damage;
        if (CurrentHP <= 0)
        {
            CurrentHP = 0;
            return true;

        }
        return false;

    }


}
