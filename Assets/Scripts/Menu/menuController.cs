using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public enum MenuState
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
    [SerializeField] PlayerController playerController;
    [SerializeField] StatusScreen statusScreen;


    public MenuState menuState;

    public event Action onMenuClose;

    public void Awake()
    {
        currentMenuSelection = 0;
        menuState = MenuState.MenuSelection;
    }

    // Update is called once per frame
    public void HandleUpdate()
    {
        switch (menuState)
        {
            case MenuState.MenuSelection:
                handleMenuSelection();
                break;
            case MenuState.Items:               
                handleItemMenu();
                break;
            case MenuState.Status:
                handleStatusScreen();
                break;
            default:
                break;
        }

    }

    private void handleStatusScreen()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            statusScreen.gameObject.SetActive(false);
            menuState = MenuState.MenuSelection;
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
                inventoryDisplay.LoadPlayerInventory();
                menuState = MenuState.Items;
            }
            else if (currentMenuSelection == 1)
            {               
                statusScreen.gameObject.SetActive(true);
                statusScreen.UpdateDisplay(playerController);
                menuState = MenuState.Status;
            }
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.X) )
        {
            onMenuClose();
        }
    }

    private void handleItemMenu()
    {
        inventoryDisplay.onInventoryClose += CloseInventory;
        inventoryDisplay.HandleItems();
    }

    private void CloseInventory()
    {       
        inventoryDisplay.gameObject.SetActive(false);
        inventoryDisplay.inventoryState = InventoryState.normal;
        menuState = MenuState.MenuSelection;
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
