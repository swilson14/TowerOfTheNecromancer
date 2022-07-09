using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BattleState
{
    StartState,
    PlayerAction,
    PlayerMove,
    EnemyMove,
    Busy
}
public class BattleSystem : MonoBehaviour
{
    [SerializeField] BattleUnit playerUnit;
    [SerializeField] BattleUnit enemyUnit;
    [SerializeField] BattleHud playerHud;
    [SerializeField] BattleHud enemyHud;
    [SerializeField] BattleDialogBox dialogBox;

    public event Action<bool> OnBattleOver;

    BattleState state;
    int currentAction;


    public void StartBattle()
    {
        StartCoroutine(SetupBattle());
    }
    public IEnumerator SetupBattle()
    {
        playerUnit.Setup();
        enemyUnit.Setup();
        playerHud.SetData(playerUnit.Player);
        enemyHud.SetData(enemyUnit.Monster);

        yield return dialogBox.TypeDialog($"Enemy {enemyUnit.Monster.monsterBase.Name} appeared!");
        yield return new WaitForSeconds(1f);
        PlayerAction();

    }

    void PlayerAction()
    {
        state = BattleState.PlayerAction;
        StartCoroutine(dialogBox.TypeDialog("Choose an action"));
        dialogBox.EnableActionSelector(true);
    }

    IEnumerator PerformPlayerAttack()
    {
        state = BattleState.Busy;
        yield return dialogBox.TypeDialog("You attacked");
        yield return new WaitForSeconds(1f);
        bool isDead = enemyUnit.Monster.TakeDamage(playerUnit.Player);
        yield return enemyHud.UpdateMonsterHP();
        if (isDead)
        {
            yield return dialogBox.TypeDialog($"{enemyUnit.Monster.monsterBase.Name} Slain");

            yield return new WaitForSeconds(2f);
            OnBattleOver(true);
        }
        else 
        {
            StartCoroutine(EnemyMove());
        }
    }

    IEnumerator EnemyMove()
    {
        state = BattleState.EnemyMove;
        yield return dialogBox.TypeDialog($"{enemyUnit.Monster.monsterBase.Name} attacked");
        yield return new WaitForSeconds(1f);
        bool isDead = playerUnit.Player.TakeDamage(enemyUnit.Monster);
        yield return playerHud.UpdatePlayerHP();

        if (isDead)
        {
            yield return dialogBox.TypeDialog($"You were defeated");

            yield return new WaitForSeconds(2f);
            OnBattleOver(false);
        }
        else
        {
            PlayerAction();
        }
    }


    public void HandleUpdate()
    {
        if (state == BattleState.PlayerAction)
        {
            HandleActionSelection();
        }
    }

    void HandleActionSelection()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (currentAction < 1)
            {
                currentAction++;
            }
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (currentAction > 0)
            {
                currentAction--;
            }
        }
        dialogBox.UpdateActionSelection(currentAction);

        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (currentAction == 0)
            {
                dialogBox.EnableActionSelector(false);
                dialogBox.EnableDialogText(true);
                StartCoroutine(PerformPlayerAttack());
                Debug.Log("Attack!");
            }
            else if (currentAction == 1)
            {
                Debug.Log("Ran away");
            }
        }

    }


}
