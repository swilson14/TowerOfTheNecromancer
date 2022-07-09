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
    Color originalColor;

    private void Awake()
    {
        image = GetComponent<Image>();
        originalPosition = image.transform.localPosition;
        originalColor = image.color;
    }

    public void Setup(MonsterBase monsterbase)
    {
        mBase = monsterbase;
        if (!isPlayer)
        {
            Monster = new Monster(mBase, level);
            image.sprite = Monster.monsterBase.FrontSprite;
        }
        else
        {
            Player = GameObject.Find("Player").GetComponent<PlayerController>().player;
        }
        image.color = originalColor;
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

    public void PlayAttackAnimation()
    {
        var sequence = DOTween.Sequence();
        if (isPlayer)
        {
            sequence.Append(image.transform.DOLocalMoveX(originalPosition.x + 50f, 0.5f));
        }
        else 
        {
            sequence.Append(image.transform.DOLocalMoveX(originalPosition.x - 50f, 0.5f));
        }

        sequence.Append(image.transform.DOLocalMoveX(originalPosition.x, 0.5f));
    }
    public void PlayHitAnimation()
    {
        var sequence = DOTween.Sequence();
        for (int i = 0; i < 3; i++)
        {
            sequence.Append(image.DOColor(Color.clear, 0.1f));
            sequence.Append(image.DOColor(originalColor, 0.1f));
        }
    }
    public void PlayFaintAnimation()
    {
        var sequence = DOTween.Sequence();
        sequence.Append(image.transform.DOLocalMoveY(originalPosition.y-150f, 0.5f));
        sequence.Join(image.DOFade(0f, 0.5f));

    }

}
