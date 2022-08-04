using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class BattleHud : MonoBehaviour
{
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text levelText;
    [SerializeField] HPBar hpBar;
    [SerializeField] GameObject expBar;

    private float normalizedHp;

    Monster _monster;
    Player _player;

    public void SetData(Player player)
    {
        _player = player;
        normalizedHp = (float)player.CurrentHP / player.MaxHp;
        nameText.text = player.Name;
        SetLevel();
        hpBar.SetHP(normalizedHp);
        setExp();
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

    public void SetPlayerHP()
    {
        normalizedHp = (float)_player.CurrentHP / _player.MaxHp;
        hpBar.SetHP(normalizedHp);
    }

    public IEnumerator UpdateMonsterHP()
    {
        normalizedHp = (float)_monster.CurrentHP / _monster.MaxHp;
        yield return hpBar.SetHpSmooth(normalizedHp);
    }

    public void setExp()
    {
        if (expBar == null)
        {
            return;
        }

        float normalizedExp = getNormalizedExp();
        expBar.transform.localScale = new Vector3(normalizedExp, 1, 1);

    }

    public IEnumerator setExpSmooth(bool reset=false)
    {
        if (expBar == null)
        {
            yield break;
        }

        if (reset)
        {
            expBar.transform.localScale = new Vector3(0,1,1);
        }

        float normalizedExp = getNormalizedExp();
        yield return expBar.transform.DOScaleX(normalizedExp, 1.5f).WaitForCompletion();
    }


    float getNormalizedExp()
    {
        int currentLevelExp = _player.GetExpForLevel(_player.Level);
        int nextLevelExp = _player.GetExpForLevel(_player.Level+1);

        float normalizedExp = (float)(_player.currentExp - currentLevelExp) / (nextLevelExp - currentLevelExp);
        return Mathf.Clamp01(normalizedExp);
    }

    public void SetLevel()
    {
        levelText.text = "lvl " + _player.Level;
    }




}
