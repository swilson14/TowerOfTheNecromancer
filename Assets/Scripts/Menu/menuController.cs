using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

enum MenuState
{
    Selection,
    Items,
    Status
}

public class menuController : MonoBehaviour
{
    int currentMenuSelection;

    [SerializeField] List<TMP_Text> menuTexts;
    [SerializeField] Color highlightedColor;

    MenuState menuState;


    public void Awake()
    {
        currentMenuSelection = 0;
        menuState = MenuState.Selection;      
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    public void HandleUpdate()
    {
        handleMenuSelection();
    }

    private void handleMenuSelection()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (currentMenuSelection < 1)
            {
                currentMenuSelection++;
            }
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (currentMenuSelection > 0)
            {
                currentMenuSelection--;
            }
        }
        UpdateMenuSelection(currentMenuSelection);

        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (currentMenuSelection == 0)
            {
                Debug.Log("Items!");
            }
            else if (currentMenuSelection == 1)
            {
                Debug.Log("Status!");
            }
        }

    }

    private void UpdateMenuSelection(int currentSelection)
    {

        for (int i = 0; i < menuTexts.Count; i++)
        {
            if (i == currentSelection)
            {
                menuTexts[i].color = highlightedColor;
            }
            else
            {
                menuTexts[i].color = Color.black;
            }
        }
    }

}
