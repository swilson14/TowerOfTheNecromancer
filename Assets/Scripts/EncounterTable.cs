using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EncounterTable", menuName = "Game/Create new encounter table")]
public class EncounterTable : ScriptableObject
{

    [SerializeField] Floor TableFloor;
    [SerializeField] List<MonsterBase> monsters;

    public Floor _floor
    {
        get { return TableFloor; }
    
    }
  
    public List<MonsterBase> Monsters
    { 
        get { return monsters; } 
    }

}
