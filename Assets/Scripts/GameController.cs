using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameState
{
    Explore,
    Battle
    
}

public class GameController : MonoBehaviour
{
    GameState gameState;

    [SerializeField] PlayerController playerController;
    [SerializeField] BattleSystem battleSystem;
    [SerializeField] Camera WorldCamera;


    // Start is called before the first frame update
    void Start()
    {
        playerController.OnEncounter += StartBattle;
        battleSystem.OnBattleOver += EndBattle;
    }

    void StartBattle()
    {
        gameState = GameState.Battle;
        battleSystem.gameObject.SetActive(true);
        WorldCamera.enabled = false;
        battleSystem.StartBattle();
    }

    void EndBattle(bool won)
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
