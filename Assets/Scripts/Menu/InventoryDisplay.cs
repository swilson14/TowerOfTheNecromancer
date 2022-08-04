using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI;

public enum InventoryState
{
    normal,
    areYouSure,
    busy,
    closed
}

public class InventoryDisplay : MonoBehaviour
{
    [SerializeField] Color highlightedColor;
    [SerializeField] PlayerController player;
    [SerializeField] GameObject CurrentItemIcon;
    [SerializeField] TMP_Text CurrentItemDescription;
    [SerializeField] GameObject ItemUI;
    [SerializeField] GameObject ItemList;
    [SerializeField] GameObject InventoryDialogBox;
    [SerializeField] TMP_Text InventoryDialogText;
    [SerializeField] List<TMP_Text> YesNoOptions;
    [SerializeField] GameController gameController;

    ItemSlot currentItemSlot;
    int currentItemSlotIndex;
    int AreYouSureSelection;
    int currentItemSelection;
    List<GameObject> itemMenuSlots;
    RectTransform ItemUIRectTransform;
    RectTransform ItemListRect;

    public event Action onInventoryClose;
    public event Action onItemUsed;


    const int ItemsInViewport = 6;
    public float ItemUIHeight;

    public InventoryState inventoryState;

    public void Awake()
    {
        AreYouSureSelection = 0;
        inventoryState = InventoryState.normal;
        itemMenuSlots = new List<GameObject>();
        currentItemSelection = 0;
        LoadPlayerInventory();
        ItemUIRectTransform = ItemUI.GetComponent<RectTransform>();
        ItemListRect = ItemList.GetComponent<RectTransform>();
        ItemUIHeight = ItemUIRectTransform.rect.height;
    }

    public void LoadPlayerInventory()
    {        
        if (player.PlayerInventory.Count > 0 && itemMenuSlots.Count == 0)
        {
            int invCount = 0;
            for (int i = 0; i < player.PlayerInventory.Count; i++)
            {
                if (invCount == 0)
                {
                    ItemUI.transform.Find("ItemName").GetComponent<TMP_Text>().text = player.PlayerInventory[i].Item.Name;
                    ItemUI.transform.Find("ItemCount").GetComponent<TMP_Text>().text = player.PlayerInventory[i].Quantity.ToString();
                    itemMenuSlots.Add(ItemUI);
                }
                else
                {
                    GameObject go = GameObject.Instantiate(ItemUI, ItemUI.transform.parent);
                    go.transform.Find("ItemName").GetComponent<TMP_Text>().text = player.PlayerInventory[i].Item.Name;
                    go.transform.Find("ItemCount").GetComponent<TMP_Text>().text = player.PlayerInventory[i].Quantity.ToString();
                    itemMenuSlots.Add(go);
                }
                invCount++;
            }
        }
        else if (player.PlayerInventory.Count > 0 && itemMenuSlots.Count > 0 && player.PlayerInventory.Count == itemMenuSlots.Count)
        {
            // refresh existing inventory
            for (int i = 0; i < player.PlayerInventory.Count; i++)
            {
                itemMenuSlots[i].transform.Find("ItemName").GetComponent<TMP_Text>().text = player.PlayerInventory[i].Item.Name;
                itemMenuSlots[i].transform.Find("ItemCount").GetComponent<TMP_Text>().text = player.PlayerInventory[i].Quantity.ToString();
            }
        }
        else if (player.PlayerInventory.Count > 0 && itemMenuSlots.Count > 0 && player.PlayerInventory.Count != itemMenuSlots.Count)
        {
            // Reset current item selection.
            currentItemSelection = 0;

            for (int i = 1; i < itemMenuSlots.Count; i++ )
            {
                GameObject.Destroy(itemMenuSlots[i].gameObject);
            }
            itemMenuSlots.RemoveAll(item => item == null);

            while (player.PlayerInventory.Count > itemMenuSlots.Count)
            {
                GameObject go = GameObject.Instantiate(ItemUI, ItemUI.transform.parent);
                itemMenuSlots.Add(go);
            }

            for (int i = 0; i < player.PlayerInventory.Count; i++)
            {
                itemMenuSlots[i].transform.Find("ItemName").GetComponent<TMP_Text>().text = player.PlayerInventory[i].Item.Name;
                itemMenuSlots[i].transform.Find("ItemCount").GetComponent<TMP_Text>().text = player.PlayerInventory[i].Quantity.ToString();
            }
        }

        else
        {
            ItemUI.transform.Find("ItemName").GetComponent<TMP_Text>().text = "You have no items!";
            ItemUI.transform.Find("ItemCount").GetComponent<TMP_Text>().text = "";
            CurrentItemIcon.SetActive(false);
            CurrentItemDescription.text = "";
            itemMenuSlots.Add(ItemUI);
        }
    }

    public int HandleItemSelection()
    {

        if (Input.GetKeyDown(KeyCode.DownArrow) && player.PlayerInventory.Count  > 1)
        {
            if (currentItemSelection < player.PlayerInventory.Count-1)
            {
                currentItemSelection++;
            }
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (currentItemSelection > 0)
            {
                currentItemSelection--;
            }
        }

        if (player.PlayerInventory.Count > 0)
        {
            UpdateItemSelection(currentItemSelection, itemMenuSlots);

            return currentItemSelection;
        }
        else
        {
            LoadPlayerInventory();
            itemMenuSlots[0].transform.Find("ItemName").GetComponent<TMP_Text>().color = Color.black;
            return -1;
        }

    }

    public void HandleItems()
    {
        switch (inventoryState)
        {
            case InventoryState.normal:
                HandleNormalInventory();
                break;
            case InventoryState.areYouSure:
                handleAreYouSure();
                break;
            default:
                break;

        }
    }

    private void HandleNormalInventory()
    {

        currentItemSlotIndex = HandleItemSelection();
        if (currentItemSlotIndex >= 0)
        {
            currentItemSlot = player.PlayerInventory[currentItemSlotIndex];
        }


        if (Input.GetKeyDown(KeyCode.Z) && player.PlayerInventory.Count > 0)
        {

            InventoryDialogBox.SetActive(true);
            if (currentItemSlot.Item.GetType() == typeof(Equipment))
            {
                InventoryDialogText.text = $"Are you sure you wish to equip {currentItemSlot.Item.Name}?";
                YesNoOptions[0].gameObject.SetActive(true);
                YesNoOptions[1].gameObject.SetActive(true);
                inventoryState = InventoryState.areYouSure;
            }
            else
            {
                InventoryDialogText.text = $"Are you sure you wish to use {currentItemSlot.Item.Name}?";
                YesNoOptions[0].gameObject.SetActive(true);
                YesNoOptions[1].gameObject.SetActive(true);
                inventoryState = InventoryState.areYouSure;
            }
        }
        if (Input.GetKeyDown(KeyCode.X))
        {
            // Exit Inventory event              
            gameObject.SetActive(false);
            onInventoryClose();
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
            StartCoroutine(UseItem(currentItemSlot));
            inventoryState = InventoryState.normal;
        }
        else if (Input.GetKeyDown(KeyCode.Z) && AreYouSureSelection == 1)
        {
            InventoryDialogBox.SetActive(false);
            inventoryState = InventoryState.normal;
        }
        else if (Input.GetKeyDown(KeyCode.X))
        {
            InventoryDialogBox.SetActive(false);
            inventoryState = InventoryState.normal;
        }
    }

    private IEnumerator UseItem(ItemSlot currentItemSlot)
    {
        inventoryState = InventoryState.busy;
        ItemBase currentItem = currentItemSlot.Item;
        int currentItemSlotIndex = player.PlayerInventory.IndexOf(currentItemSlot);

        bool tryItem = currentItem.Use(player);

        if (tryItem)
        {
            InventoryDialogText.text = $"You used {currentItem.Name}";
            player.PlayerInventory[currentItemSlotIndex].Quantity--;
            if (player.PlayerInventory[currentItemSlotIndex].Quantity == 0)
            {
                player.PlayerInventory.Remove(currentItemSlot);
            }
            LoadPlayerInventory();
            yield return new WaitForSeconds(0.5f);
            InventoryDialogBox.SetActive(false);
            inventoryState = InventoryState.normal;
            onItemUsed();
        }
        else if (currentItem.GetType() == typeof(Equipment))
        {
            InventoryDialogText.text = $"{currentItem.Name} has been equipped";
            LoadPlayerInventory();
            inventoryState = InventoryState.normal;
            onItemUsed();
        }
        else
        {
            InventoryDialogText.text = $"{currentItem.Name} can't be used right now";
        }

        yield return new WaitForSeconds(1f);
        if (gameController.gameState == GameState.Explore)
        {
            inventoryState = InventoryState.normal;
        }
        InventoryDialogBox.SetActive(false);

    }




    private void UpdateItemSelection(int currentSelection, List<GameObject> menuSlots)
    {
        ItemBase currentItem;

        for (int i = 0; i < player.PlayerInventory.Count; i++)
        {
            if (i == currentSelection)
            {
                menuSlots[i].transform.Find("ItemName").GetComponent<TMP_Text>().color = highlightedColor;
                // Load the name and icon from Player Inventory
                currentItem = player.PlayerInventory[i].Item;
                CurrentItemDescription.text = currentItem.Description;
                CurrentItemIcon.GetComponent<Image>().sprite = currentItem.ImageSprite;
            }
            else
            {
                menuSlots[i].transform.Find("ItemName").GetComponent<TMP_Text>().color = Color.black;
            }
        }      
        handleScrolling();
    }

    void handleScrolling()
    {
        float scrollPosition = Mathf.Clamp(currentItemSelection - ItemsInViewport / 2, 0 ,currentItemSelection) * ItemUIHeight;

        ItemListRect.localPosition = new Vector2(ItemListRect.localPosition.x, scrollPosition);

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
