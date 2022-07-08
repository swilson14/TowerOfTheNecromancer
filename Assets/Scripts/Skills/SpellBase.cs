using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SpellElement
{
    Fire,
    Water,
    Lightning,
    Earth,
    Chaos,
    Holy
}
[CreateAssetMenu(fileName = "Spell", menuName = "Magic/Create new spell")]
public class SpellBase : ScriptableObject
{
    [SerializeField] string spellName;

    [TextArea]
    [SerializeField] string description;

    [SerializeField] SpellElement element;
    [SerializeField] int power;
    [SerializeField] int mP;


    public string SpellName
    {
        get { return spellName; }
    }

    public string Description
    {
        get { return description; }
    }
    public int Power
    {
        get { return power; }
    }

    public int MP
    {
        get { return mP; }
    }

    public SpellElement Element 
    {
        get { return element; }
    }


}
