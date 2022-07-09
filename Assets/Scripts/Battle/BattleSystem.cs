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
    Busy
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

    void ActionSelection()
    {       
        StartCoroutine(dialogBox.TypeDialog("Choose an action"));
        dialogBox.EnableActionSelector(true);
        Timer timer = new Timer(1000);
        timer.Elapsed += enablePlayerAction;
        timer.AutoReset = false;
        timer.Enabled = true;
    }

    private void enablePlayerAction(object sender, ElapsedEventArgs e)
    {
        state = BattleState.ActionSelection;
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


            yield return new WaitForSeconds(2f);
            OnBattleOver(BattleResult.Victory);
        }
        else 
        {
            StartCoroutine(EnemyAttack());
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
            ActionSelection();
        }
    }


    public void HandleUpdate()
    {
        if (state == BattleState.ActionSelection)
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
                StartCoroutine(PlayerAttack());            
            }
            else if (currentAction == 1)
            {
                StartCoroutine(TryToFlee());              
            }
        }

    }

    void ChooseFirstTurn()
    {
        if (playerUnit.Player.Speed >= enemyUnit.Monster.Speed)
        {
            ActionSelection();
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
            ActionSelection();
            yield break;
        }

        yield return (dialogBox.TypeDialog("You fled the battle"));
        yield return new WaitForSeconds(1f);
        OnBattleOver(BattleResult.Fled);
    }



}
