using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleHud : MonoBehaviour
{
    [SerializeField] Text nameText;
    [SerializeField] Text levelText;
    [SerializeField] HPBar hpBar;
    private float normalizedHp;
    public void SetData(Player player)
    {
        normalizedHp = player.CurrentHP / player.MaxHp;
        nameText.text = player.Name;
        levelText.text = "lvl " + player.Level;
        hpBar.SetHP(normalizedHp);        
    }

    public void SetData(Monster monster)
    {
        normalizedHp = monster.CurrentHP / monster.MaxHp;
        nameText.text = monster.monsterBase.Name;
        levelText.text = "";
        hpBar.SetHP(normalizedHp);
    }

}
