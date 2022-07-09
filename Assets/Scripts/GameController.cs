using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System;

public enum GameState
{
    Explore,
    Battle,
    ScreenTransition
}

public enum Floor
{
    Basement,
    _1F,
    _2F,
    _3F,
    _4F,
    _5F,
    _6F,
    _7F,
    _8F,
    _9F,
    _10F,
    _11F,
    _12F,
    _13F,
    _14F,
    _15F
}



public class GameController : MonoBehaviour
{
    GameState gameState;
    public Floor floor;
    [SerializeField] PlayerController playerController;
    [SerializeField] BattleSystem battleSystem;
    [SerializeField] Camera WorldCamera;
    [SerializeField] List<FloorTransition> floorTransition;
    [SerializeField] GameObject blackoutSquare;
    [SerializeField] GameObject floorText;

    [SerializeField] Dictionary<Floor, List<MonsterBase>> encounterTable;

    GameObject upstairs;
    GameObject downstairs;

    int FloorNumber = 0;

    // Start is called before the first frame update
    void Start()
    {
        floor = Floor.Basement;
        var MoveUpstairs = floorTransition[0];
        var MoveDownstairs = floorTransition[1];

        upstairs = MoveUpstairs.gameObject;
        downstairs = MoveDownstairs.gameObject;

        playerController.OnEncounter += StartBattle;
        battleSystem.OnBattleOver += EndBattle;
        MoveUpstairs.ChangeFloor += NextFloor;
        MoveDownstairs.ChangeFloor += NextFloor;
    }

    void NextFloor(StairDirection stairs)
    {
        gameState = GameState.ScreenTransition;
        string floorString = floor.ToString();
        Vector3 targetPosition;
        if (stairs == StairDirection.Upstairs)
        {
            FloorNumber++;
            floor = (Floor)FloorNumber;
            floorString = floor.ToString().Replace("_", "");
            floorText.GetComponent<TMP_Text>().text = floorString;
            targetPosition = new Vector3(downstairs.transform.position.x, downstairs.transform.position.y + 1);
            StartCoroutine(FloorBlackout(targetPosition,stairs));
        }
        else if (stairs == StairDirection.Downstairs)
        {
            if (floor != Floor.Basement)
            {
                FloorNumber--;
                floor = (Floor)FloorNumber;
            }
            floorString = floor.ToString().Replace("_", "");
            floorText.GetComponent<TMP_Text>().text = floorString;
            targetPosition = new Vector3(upstairs.transform.position.x, upstairs.transform.position.y - 1);
            StartCoroutine(FloorBlackout(targetPosition, stairs));
        }
    }

    IEnumerator FloorBlackout(Vector3 targetPosition, StairDirection stairDirection, bool fadeToBlack = true)
    {
        Image blackoutSquareImg = blackoutSquare.GetComponent<Image>();

        var sequence = DOTween.Sequence();
        if (fadeToBlack)
        {
            floorText.SetActive(true);
            sequence.Append(blackoutSquareImg.DOFade(255f, 0.5f));
            yield return new WaitForSeconds(0.3f);
            playerController.gameObject.SetActive(false);
            yield return playerController.Teleport(targetPosition);
            playerController.gameObject.SetActive(true);
            yield return FloorBlackout(targetPosition,stairDirection,false);
        }
        else 
        {
            sequence.Append(blackoutSquareImg.DOFade(0f, 0.5f));
            floorText.SetActive(false);
        }
        yield return new WaitForSeconds(0.75f);
        gameState = GameState.Explore;
    }

    void StartBattle()
    {
        gameState = GameState.Battle;
        battleSystem.gameObject.SetActive(true);
        WorldCamera.enabled = false;
        MonsterBase mBase = SelectMonsterBase();
        battleSystem.StartBattle(mBase);
    }

    private MonsterBase SelectMonsterBase()
    {
        throw new NotImplementedException();
    }

    void EndBattle(BattleResult battleResult)
    {
        gameState = GameState.Explore;
        battleSystem.gameObject.SetActive(false);
        WorldCamera.enabled = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameState == GameState.Explore)
        {
            playerController.HandleUpdate();
        }
        else if (gameState == GameState.Battle)
        {
            battleSystem.HandleUpdate();
        }       
    }
}
