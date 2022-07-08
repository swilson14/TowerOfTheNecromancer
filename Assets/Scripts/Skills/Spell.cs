using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spell 
{
    public SpellBase Base { get; set; }
    public int MP { get; set; }

    public Spell(SpellBase Sbase)
    {
        Base = Sbase;
        MP = Base.MP;
    }
}
