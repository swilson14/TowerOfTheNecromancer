using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum MonsterType
{
    None,
    Animal,
    Undead
}

[System.Serializable]
public class LearnableSpell
{
    [SerializeField] SpellBase spellBase;
    [SerializeField] int level;

    public SpellBase SBase
    {
        get { return spellBase; }
    }

    public int Level
    { 
        get { return level; } 
    }
}

[CreateAssetMenu(fileName = "Monster", menuName = "Monster/Create new monster")]
public class MonsterBase : ScriptableObject
{
    [SerializeField] string monsterName;

    [TextArea]
    [SerializeField] string description;

    [SerializeField] Sprite frontSprite;

    [SerializeField] MonsterType type;

    [SerializeField] int maxHp;
    [SerializeField] int maxMp;
    [SerializeField] int attack;
    [SerializeField] int defense;
    [SerializeField] int magicPower;
    [SerializeField] int magicDefense;
    [SerializeField] int speed;
    [SerializeField] bool isBoss;
    [SerializeField] int expYield;

    [SerializeField] List<LearnableSpell> learnableSpells;



    public string Name 
    {
        get { return monsterName; }
    }

    public int ExpYield
    {
        get { return expYield; }
    }

    public bool IsBoss
    {
        get { return isBoss; } set { isBoss = value; } 
    }

    public string Description
    {
        get { return description; }
    }

    public MonsterType Type
    {
        get { return type; }
    }
    public Sprite FrontSprite
    {
        get { return frontSprite; }
    }
    public int MaxHp
    {
        get { return maxHp; }
    }
    public int MaxMp
    {
        get { return maxMp; }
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
    public int Speed
    {
        get { return speed; }
    }

    public List<LearnableSpell> LearnableSpells 
    {
        get { return learnableSpells; }
    }





}
