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
    int AreYouSureSelection;
    [SerializeField] List<TMP_Text> parentMenuTexts;
    [SerializeField] Color highlightedColor;
    [SerializeField] InventoryDisplay inventoryDisplay;
    [SerializeField] GameObject InventoryDialogBox;
    [SerializeField] TMP_Text InventoryDialogText;
    [SerializeField] List<TMP_Text> YesNoOptions;
    [SerializeField] PlayerController playerController;
    [SerializeField] StatusScreen statusScreen;

    ItemSlot currentItemSlot;
    int currentItemSlotIndex;

    public MenuState menuState;

    public event Action onMenuClose;

    public void Awake()
    {
        currentMenuSelection = 0;
        AreYouSureSelection = 0;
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
            case MenuState.AreYouSure:
                handleAreYouSure();
                break;
            case MenuState.Status:
                handleStatusScreen();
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
        
        currentItemSlotIndex = inventoryDisplay.HandleItemSelection();
        if (currentItemSlotIndex >= 0)
        {
            currentItemSlot = playerController.PlayerInventory[currentItemSlotIndex];
        }
        if (Input.GetKeyDown(KeyCode.Z) && playerController.PlayerInventory.Count > 0)
        {
            YesNoOptions[0].gameObject.SetActive(true);
            YesNoOptions[1].gameObject.SetActive(true);
            InventoryDialogBox.SetActive(true);
            if (currentItemSlot.Item.GetType() == typeof(Equipment))
            {
                InventoryDialogText.text = $"Are you sure you wish to equip {currentItemSlot.Item.Name}?";               
            }
            else
            {
                InventoryDialogText.text = $"Are you sure you wish to use {currentItemSlot.Item.Name}?";
            }
            menuState = MenuState.AreYouSure;            
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            inventoryDisplay.gameObject.SetActive(false);
            menuState = MenuState.MenuSelection;
        }
    }

    private void handleAreYouSure()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (AreYouSureSelection < 1)
            {
                AreYouSureSelection++;
            }
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (AreYouSureSelection > 0)
            {
                AreYouSureSelection--;
            }
        }

        UpdateMenuSelection(AreYouSureSelection, YesNoOptions);

        if (Input.GetKeyDown(KeyCode.Z) && AreYouSureSelection == 0)
        {           
            YesNoOptions[0].gameObject.SetActive(false);
            YesNoOptions[1].gameObject.SetActive(false);
            
            StartCoroutine(UseItem());
        }
        else if (Input.GetKeyDown(KeyCode.Z) && AreYouSureSelection == 1)
        {
            InventoryDialogBox.SetActive(false);
            menuState = MenuState.Items;
        }
        else if (Input.GetKeyDown(KeyCode.X))
        {
            InventoryDialogBox.SetActive(false);
            menuState = MenuState.Items;
        }


    }

    private IEnumerator UseItem()
    {
        ItemBase currentItem = currentItemSlot.Item;
        bool tryItem = currentItem.Use(playerController);
        menuState = MenuState.UseItem;
        if (tryItem)
        {
            InventoryDialogText.text = $"You used {currentItem.Name}";
            playerController.PlayerInventory[currentItemSlotIndex].Quantity--;
            if (playerController.PlayerInventory[currentItemSlotIndex].Quantity == 0)
            {
                playerController.PlayerInventory.Remove(currentItemSlot);
            }
            inventoryDisplay.LoadPlayerInventory();
        }
        else if (currentItem.GetType() == typeof(Equipment))
        {
            InventoryDialogText.text = $"{currentItem.Name} has been equipped";
            inventoryDisplay.LoadPlayerInventory();
        }
        else
        {
            InventoryDialogText.text = $"{currentItem.Name} can't be used right now";
        }

        yield return new WaitForSeconds(1f);
        menuState = MenuState.Items;
        InventoryDialogBox.SetActive(false);
        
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
