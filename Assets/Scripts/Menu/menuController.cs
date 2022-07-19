using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

enum MenuState
{
    MenuSelection,
    Items,
    Status,
    UseItem,
    AreYouSure
}

public class menuController : MonoBehaviour
{
    int currentMenuSelection;

    [SerializeField] List<TMP_Text> parentMenuTexts;
    [SerializeField] Color highlightedColor;
    [SerializeField] InventoryDisplay inventoryDisplay;
    [SerializeField] GameObject InventoryDialogBox;
    [SerializeField] TMP_Text InventoryDialogText;
    [SerializeField] List<TMP_Text> YesNoOptions;

    MenuState menuState;

    public event Action onMenuClose;

    public void Awake()
    {
        currentMenuSelection = 0;
        menuState = MenuState.MenuSelection;
    }

    // Update is called once per frame
    public void HandleUpdate()
    {
        if (menuState == MenuState.MenuSelection)
        {
            handleMenuSelection();
        }
        else if (menuState == MenuState.Items)
        {
            handleItemMenu();
        }       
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
        UpdateMenuSelection(currentMenuSelection, parentMenuTexts);

        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (currentMenuSelection == 0)
            {
                inventoryDisplay.gameObject.SetActive(true);
                menuState = MenuState.Items;
            }
            else if (currentMenuSelection == 1)
            {
                Debug.Log("Status!");
            }
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.X) )
        {
            onMenuClose();
        }
    }

    private void handleItemMenu()
    {
        ItemBase currentItem = inventoryDisplay.HandleItemSelection();

        if (Input.GetKeyDown(KeyCode.Z))
        {
            Debug.Log("Use item");
        }
        if (Input.GetKeyDown(KeyCode.X))
        {
            inventoryDisplay.gameObject.SetActive(false);
            menuState = MenuState.MenuSelection;
        }
    }


    private void UpdateMenuSelection(int currentSelection, List<TMP_Text> menuTexts)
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
