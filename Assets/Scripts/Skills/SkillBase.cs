using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Skill", menuName = "Skill/Create new skill")]
public class SkillBase : ScriptableObject
{
    [SerializeField] string skillName;

    [TextArea]
    [SerializeField] string description;
    
    [SerializeField] float attackMultiplier;
    [SerializeField] int mP;

    public string SkillName
    {
        get { return skillName; }
    }

    public string Description
    {
        get { return description; }
    }
    public float AttackMultiplier
    {
        get { return attackMultiplier; }
    }

    public int MP
    {
        get { return mP; }
    }

}
