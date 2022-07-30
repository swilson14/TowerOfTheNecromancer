using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System;
using UnityEngine.SceneManagement;

public enum GameState
{
    Explore,
    Battle,
    ScreenTransition,
    WaitForDialog,
    OverworldMenu
}

public enum Floor
{
    Basement,
    _1F,
    _2F,
    _3F,
    _4F,
}



public class GameController : MonoBehaviour
{
    public GameState gameState;
    public Floor floor;
    [SerializeField] PlayerController playerController;
    [SerializeField] BattleSystem battleSystem;
    [SerializeField] Camera WorldCamera;
    [SerializeField] List<FloorTransition> floorTransition;
    [SerializeField] GameObject blackoutSquare;
    [SerializeField] GameObject floorText;
    [SerializeField] List<EncounterTable> encounterTables;
    [SerializeField] List<MonsterBase> bossMonsters;
    [SerializeField] GameObject Boss;
    [SerializeField] int GameOverSceneIndex;
    [SerializeField] menuController _menuController;
    [SerializeField] Switch _Switch;
    [SerializeField] Chest chest;

    List<FloorObjects> floorObjectList;
    public Floor[] floors;

    GameObject upstairs;
    GameObject downstairs;

    public bool chestSpawned;

    int FloorNumber = 0;

    private void Awake()
    {
        floorObjectList = new List<FloorObjects>();
        floors = (Floor[])Enum.GetValues(typeof(Floor));
        foreach (Floor f in floors)
        {
            if (f == Floor.Basement)
            {
                floorObjectList.Add(new FloorObjects(f, _Switch.gameObject.transform.position, false, true));
            }
            else
            {

                floorObjectList.Add(new FloorObjects(f, _Switch.gameObject.transform.position, false, false));
            }
        }
        _Switch.floorObjectList = floorObjectList;
        chest.floorObjectList = floorObjectList;

        gameState = GameState.Explore;
        floor = Floor.Basement;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Start is called before the first frame update
    void Start()
    {
        var MoveUpstairs = floorTransition[0];
        var MoveDownstairs = floorTransition[1];

        upstairs = MoveUpstairs.gameObject;
        downstairs = MoveDownstairs.gameObject;

        playerController.OnEncounter += StartBattle;
        battleSystem.OnBattleOver += EndBattle;
        MoveUpstairs.ChangeFloor += NextFloor;
        MoveDownstairs.ChangeFloor += NextFloor;
        _menuController.onMenuClose += CloseMenu;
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
            targetPosition = new Vector3(downstairs.transform.position.x, downstairs.transform.position.y + 1.3f);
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
            targetPosition = new Vector3(upstairs.transform.position.x, upstairs.transform.position.y - 1.3f);
            StartCoroutine(FloorBlackout(targetPosition, stairs));
        }
    }

    IEnumerator FloorBlackout(Vector3 targetPosition, StairDirection stairDirection, bool fadeToBlack = true)
    {
        Image blackoutSquareImg = blackoutSquare.GetComponent<Image>();

        var sequence = DOTween.Sequence();
        if (fadeToBlack)
        {
            _Switch.currentFloor = floor;
            chest.currentFloor = floor;
            floorText.SetActive(true);
            sequence.Append(blackoutSquareImg.DOFade(255f, 0.5f));

            if (floor != Floor.Basement && floor != Floor._4F)
            {
                downstairs.SetActive(true);
                // Reset switch and check if Upstairs should be active
                upstairs.SetActive(_Switch.ResetSwitch());
                chest.ResetChest();
            }
            else if (floor == Floor._4F)
            {
                playerController.RandomEncounterActive = false;
                downstairs.SetActive(false);
                upstairs.SetActive(false);
                _Switch.gameObject.SetActive(false);
                chest.transform.parent.gameObject.SetActive(false);
                Boss.SetActive(true);
            }
            else
            {
                downstairs.SetActive(false);
                _Switch.ResetSwitch();
                chest.ResetChest();
                upstairs.SetActive(true);
            }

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
        yield return new WaitForSeconds(0.9f);

        gameState = GameState.Explore;
    }

    public void StartBattle(bool bossBattle)
    {
        gameState = GameState.Battle;
        MonsterBase mBase = (MonsterBase)ScriptableObject.CreateInstance("MonsterBase");
        if (bossBattle)
        {
            mBase = SelectBossMonster(floor);
        }
        else
        {
            mBase = SelectMonsterBase(floor);
        }
        battleSystem.gameObject.SetActive(true);
        WorldCamera.enabled = false;
        battleSystem.StartBattle(mBase);
    }

    public void CloseMenu()
    {
        _menuController.gameObject.SetActive(false);
        gameState = GameState.Explore;

    }


    private MonsterBase SelectMonsterBase(Floor currentFloor)
    {
        foreach (EncounterTable et in encounterTables)
        {
            
            if (et._floor == currentFloor)
            {
                if (et.Monsters.Count == 1)
                {
                    return et.Monsters[0];
                }
                else 
                {
                    int SelectedMonsterIndex = UnityEngine.Random.Range(0, et.Monsters.Count);
                    return et.Monsters[SelectedMonsterIndex];
                }

            }           
        }
        // Default case will be the first monster from the first table.
        return encounterTables[0].Monsters[0];       
    }

    private MonsterBase SelectBossMonster(Floor currentFloor)
    {
        switch (currentFloor)
        {
            case Floor._4F:
                return bossMonsters[0];
            default:
                return bossMonsters[0];
        }

    }

    void EndBattle(BattleResult battleResult)
    {
        if (battleResult != BattleResult.Defeat)
        {
            gameState = GameState.Explore;
            battleSystem.gameObject.SetActive(false);
            WorldCamera.enabled = true;
        }
        else
        {
            StartCoroutine(SwitchScene(GameOverSceneIndex));
        }

    }

    // Update is called once per frame
    void Update()
    {
        // slight hack to deal with inconsistent game state.
        if (battleSystem.gameObject.activeInHierarchy == true)
        {
            gameState = GameState.Battle;
        }

        if (gameState == GameState.Explore)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                gameState = GameState.OverworldMenu;
                _menuController.gameObject.SetActive(true);
            }

            playerController.HandleUpdate();
        }
        else if (gameState == GameState.Battle)
        {
            battleSystem.HandleUpdate();
        }
        else if (gameState == GameState.OverworldMenu)
        {
            _menuController.HandleUpdate();
        }
    }
    public IEnumerator SwitchScene(int SceneToLoad)
    {
        yield return SceneManager.LoadSceneAsync(SceneToLoad);
    }


}
