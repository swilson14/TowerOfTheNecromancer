using System;
using System.Collections;
using System.Collections.Generic;
using System.Timers;
using UnityEngine;

public enum BattleState
{
    StartState,
    ActionSelection,
    PerformAttack,
    Busy,
    Inventory
}
public enum BattleResult
{
    Victory,
    Defeat,
    Fled
}


public class BattleSystem : MonoBehaviour
{
    [SerializeField] BattleUnit playerUnit;
    [SerializeField] BattleUnit enemyUnit;
    [SerializeField] BattleHud playerHud;
    [SerializeField] BattleHud enemyHud;
    [SerializeField] BattleDialogBox dialogBox;
    [SerializeField] InventoryDisplay inventory;

    public event Action<BattleResult> OnBattleOver;

    BattleState state;
    int currentAction;
    bool isBossBattle;

    public void StartBattle(MonsterBase mbase)
    {
        StartCoroutine(SetupBattle(mbase));
    }
    public IEnumerator SetupBattle(MonsterBase mbase)
    {
        playerUnit.Setup(mbase);
        enemyUnit.Setup(mbase);
        playerHud.SetData(playerUnit.Player);
        enemyHud.SetData(enemyUnit.Monster);

        isBossBattle = enemyUnit.Monster.monsterBase.IsBoss;

        yield return dialogBox.TypeDialog($"Enemy {enemyUnit.Monster.monsterBase.Name} appeared!");
        yield return new WaitForSeconds(1f);

        ChooseFirstTurn();
    }

    IEnumerator ActionSelection()
    {       
        yield return dialogBox.TypeDialog("Choose an action");
        yield return new WaitForSeconds(0.5f);
        state = BattleState.ActionSelection;
        dialogBox.EnableActionSelector(true);
    }

    IEnumerator PlayerAttack()
    {
        state = BattleState.PerformAttack;

        yield return dialogBox.TypeDialog("You attacked");

        playerUnit.PlayAttackAnimation();
        yield return new WaitForSeconds(1f);
        enemyUnit.PlayHitAnimation();
        bool isDead = enemyUnit.Monster.TakeDamage(playerUnit.Player);
        yield return enemyHud.UpdateMonsterHP();
        if (isDead)
        {
            yield return dialogBox.TypeDialog($"Enemy {enemyUnit.Monster.monsterBase.Name} slain");
            yield return new WaitForSeconds(0.3f);
            enemyUnit.PlayFaintAnimation();

            // Exp Gain
            int expYield = enemyUnit.Monster.monsterBase.ExpYield;
            int enemyLevel = enemyUnit.Monster.level;

            int expGain = Mathf.FloorToInt((expYield * enemyLevel));
            playerUnit.Player.currentExp += expGain;
            yield return dialogBox.TypeDialog($"You gained {expGain} exp");
            yield return playerHud.setExpSmooth();

            // Check Level Up
            while (playerUnit.Player.CheckForLevelUp())
            {
                playerHud.SetLevel();
                yield return dialogBox.TypeDialog($"You grew to level {playerUnit.Player.Level}");

                yield return playerHud.setExpSmooth(true);

            }


            yield return new WaitForSeconds(1.5f);
            OnBattleOver(BattleResult.Victory);
        }
        else 
        {
            yield return EnemyAttack();
        }
    }

    IEnumerator EnemyAttack()
    {
        state = BattleState.PerformAttack;
 
        yield return dialogBox.TypeDialog($"{enemyUnit.Monster.monsterBase.Name} attacked");
        enemyUnit.PlayAttackAnimation();
        yield return new WaitForSeconds(1f);
        playerUnit.PlayHitAnimation();
        bool isDead = playerUnit.Player.TakeDamage(enemyUnit.Monster);
        yield return playerHud.UpdatePlayerHP();

        if (isDead)
        {
            yield return dialogBox.TypeDialog($"You were defeated");
            playerUnit.PlayFaintAnimation();

            yield return new WaitForSeconds(2f);
            OnBattleOver(BattleResult.Defeat);
        }
        else
        {
            yield return ActionSelection();
        }
    }


    public void HandleUpdate()
    {
        switch (state)
        {
            case BattleState.ActionSelection:
                HandleActionSelection();
                break;
            case BattleState.Inventory:
                HandleInventory();
                break;
            default:
                break;
        }
    }

    private void HandleInventory()
    {
        inventory.onInventoryClose += CloseInventory;
        inventory.onItemUsed += UseItemAction;
        inventory.HandleItems();
    }

    private void UseItemAction()
    {
        if (state == BattleState.Inventory)
        {
            state = BattleState.Busy;
            inventory.onItemUsed -= UseItemAction;
            inventory.gameObject.SetActive(false);
            dialogBox.EnableActionSelector(false);
            playerHud.SetPlayerHP();
            StartCoroutine(EnemyAttack());
        }
    }

    private void CloseInventory()
    {
        inventory.gameObject.SetActive(false);
        state = BattleState.ActionSelection;
    }

    void HandleActionSelection()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (currentAction <= 1)
            {
                currentAction += 2;
            }
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (currentAction > 1)
            {
                currentAction -= 2;
            }
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (currentAction % 2 == 0)
            {
                currentAction++;
            }
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (currentAction % 2 != 0)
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
                StartCoroutine(PlayerAttack());
            }
            else if (currentAction == 1)
            {
                // Battle Item Menu
                OpenInventory();
            }
            else if (currentAction == 2)
            {
                // Skills/Spells Menu
            }
            else if (currentAction == 3)
            {
                StartCoroutine(TryToFlee());
            }
        }

    }

    private void OpenInventory()
    {    
        inventory.gameObject.SetActive(true);
        inventory.LoadPlayerInventory();
        state = BattleState.Inventory;
    }

    void ChooseFirstTurn()
    {
        if (playerUnit.Player.Speed >= enemyUnit.Monster.Speed)
        {
            StartCoroutine(ActionSelection());
        }
        else 
        {
            StartCoroutine(EnemyAttack());
        }       
    }


    public IEnumerator TryToFlee()
    {
        state = BattleState.Busy;

        if (isBossBattle)
        {
            yield return (dialogBox.TypeDialog("You can't run from this fight"));
            yield return (ActionSelection());
            yield break;
        }

        yield return (dialogBox.TypeDialog("You fled the battle"));
        yield return new WaitForSeconds(1f);
        OnBattleOver(BattleResult.Fled);
    }



}
