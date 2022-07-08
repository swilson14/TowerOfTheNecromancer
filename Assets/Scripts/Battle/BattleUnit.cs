using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleUnit : MonoBehaviour
{
    [SerializeField] MonsterBase mBase;
    [SerializeField] int level;
    [SerializeField] bool isPlayer;
    public Player Player { get; set; }
    public Monster Monster { get; set; }

    public void Setup()
    {
        if (mBase != null)
        {
            Monster = new Monster(mBase, level);
        }
        if (!isPlayer)
        {           
            GetComponent<Image>().sprite = Monster.monsterBase.FrontSprite;
        }
        else
        {
            Player = GameObject.Find("Player").GetComponent<PlayerController>().player;
        }

    }

}
