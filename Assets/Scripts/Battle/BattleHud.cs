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

    Monster _monster;
    Player _player;

    public void SetData(Player player)
    {
        _player = player;
        normalizedHp = (float)player.CurrentHP / player.MaxHp;
        nameText.text = player.Name;
        levelText.text = "lvl " + player.Level;
        hpBar.SetHP(normalizedHp);        
    }

    public void SetData(Monster monster)
    {
        _monster = monster;
        normalizedHp = monster.CurrentHP / monster.MaxHp;
        nameText.text = monster.monsterBase.Name;
        levelText.text = "";
        hpBar.SetHP(normalizedHp);
    }

    public IEnumerator UpdatePlayerHP()
    {
        normalizedHp = (float)_player.CurrentHP / _player.MaxHp;
        yield return hpBar.SetHpSmooth(normalizedHp);
    }
    public IEnumerator UpdateMonsterHP()
    {
        normalizedHp = (float)_monster.CurrentHP / _monster.MaxHp;
        yield return hpBar.SetHpSmooth(normalizedHp);
    }



}
