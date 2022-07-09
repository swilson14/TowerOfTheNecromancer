using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class BattleUnit : MonoBehaviour
{
    [SerializeField] MonsterBase mBase;
    [SerializeField] int level;
    [SerializeField] bool isPlayer;
    public Player Player { get; set; }
    public Monster Monster { get; set; }

    Image image;

    Vector3 originalPosition;

    private void Awake()
    {
        image = GetComponent<Image>();
        originalPosition = image.transform.localPosition;
    }

    public void Setup()
    {
        if (mBase != null)
        {
            Monster = new Monster(mBase, level);
        }
        if (!isPlayer)
        {
            image.sprite = Monster.monsterBase.FrontSprite;
        }
        else
        {
            Player = GameObject.Find("Player").GetComponent<PlayerController>().player;
        }
        PlayEnterAnimation();
    }

    public void PlayEnterAnimation()
    {
        if (isPlayer)
        {
            image.transform.localPosition = new Vector3(-500f, originalPosition.y);

        }
        else 
        {
            image.transform.localPosition = new Vector3(500f, originalPosition.y);
        }

        image.transform.DOLocalMoveX(originalPosition.x, 1f);
    }


}
