using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class BossTrigger : MonoBehaviour
{
    [SerializeField] GameObject DialogBox;
    [SerializeField] TMP_Text Textbox;
    [SerializeField] int lettersPerSecond;
    [SerializeField] GameController gameController;
 
    string DialogString;

    private bool PlayerInRange;

    // Start is called before the first frame update
    void Start()
    {
        PlayerInRange = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z) && PlayerInRange && gameController.gameState == GameState.Explore )
        {
            if (DialogBox.activeInHierarchy)
            {
                DialogBox.SetActive(false);
            }
            else 
            {
                StartCoroutine(BossFight());
            }
            
        }

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerInRange = false;
        }
    }

    public IEnumerator TypeDialog(string dialog)
    {
        Textbox.text = "";
        foreach (char letter in dialog.ToCharArray())
        {
            Textbox.text += letter;
            yield return new WaitForSeconds(1f / lettersPerSecond);
        }
    }
    public IEnumerator BossFight()
    {
        DialogBox.SetActive(true);
        gameController.gameState = GameState.WaitForDialog;
        yield return TypeDialog("I see you managed to climb my tower");
        yield return new WaitForSeconds(0.5f);
        yield return TypeDialog("I've been waiting for a long time for a worthy opponent");
        yield return new WaitForSeconds(0.5f);
        yield return TypeDialog("Now you die!");
        yield return new WaitForSeconds(0.5f);
        DialogBox.SetActive(false);
        gameController.StartBattle(true);
    }



}
