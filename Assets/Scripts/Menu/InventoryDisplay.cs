using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI;

enum InventoryState
{
    Normal,
    Busy,
    AreYouSure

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

    bool canUseItem;

    int confirmSelection;
    int currentItemSelection;
    List<TMP_Text> itemMenuTexts;
    RectTransform ItemUIRectTransform;
    RectTransform ItemListRect;
    InventoryState inventoryState;

    const int ItemsInViewport = 6;
    

    public float ItemUIHeight => ItemUIRectTransform.rect.height;

    public void Awake()
    {
        currentItemSelection = 0;
        confirmSelection = 0;
        bool canUseItem = false;
        LoadPlayerInventory();
        ItemUIRectTransform = ItemUI.GetComponent<RectTransform>();
        ItemListRect = ItemList.GetComponent<RectTransform>();
        inventoryState = InventoryState.Normal;
    }

    

    private void LoadPlayerInventory()
    {

        itemMenuTexts = new List<TMP_Text>();
        if (player.PlayerInventory.Count > 0)
        {
            int invCount = 0;
            foreach (var item in player.PlayerInventory)
            {
                if (invCount == 0)
                {
                    SetItemText(ItemUI, item.Key);
                    itemMenuTexts.Add(ItemUI.transform.Find("ItemName").GetComponent<TMP_Text>());
                }
                else
                {
                    GameObject go = GameObject.Instantiate(ItemUI, ItemUI.transform.parent);
                    SetItemText(go, item.Key);
                    itemMenuTexts.Add(go.transform.Find("ItemName").GetComponent<TMP_Text>());
                }
                invCount++;
            }
        }
        else 
        {
            ItemUI.transform.Find("ItemName").GetComponent<TMP_Text>().text = "You have no items!";
            ItemUI.transform.Find("ItemCount").GetComponent<TMP_Text>().text = "";
            CurrentItemIcon.SetActive(false);
            CurrentItemDescription.text = "";

        }
    }


    private void SetItemText(GameObject itemUI, ItemBase item)
    {
        itemUI.transform.Find("ItemName").GetComponent<TMP_Text>().text = item.Name;
        itemUI.transform.Find("ItemCount").GetComponent<TMP_Text>().text = player.PlayerInventory[item].ToString();
    }

    public void HandleItemSelection()
    {
        ItemBase selectedItemBase = new ItemBase();

        if (ItemUI.transform.Find("ItemName").GetComponent<TMP_Text>().text != "You have no items!")
        {
            selectedItemBase = UpdateItemSelection(currentItemSelection, itemMenuTexts);
        }

        if (Input.GetKeyDown(KeyCode.DownArrow) && inventoryState == InventoryState.Normal && itemMenuTexts.Count > 1)
        {
            if (currentItemSelection < 1)
            {
                currentItemSelection++;
            }
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow) && inventoryState == InventoryState.Normal)
        {
            if (currentItemSelection > 0)
            {
                currentItemSelection--;
            }
        }
       


        if (Input.GetKeyDown(KeyCode.Z) && inventoryState == InventoryState.Normal)
        {
            if (selectedItemBase.GetType() == typeof(HealingItem))
            {
                InventoryDialogBox.SetActive(true);
                inventoryState = InventoryState.AreYouSure;
                InventoryDialogText.text = "Are you sure you wish to use that item?";
                
            }
            else
            {
                InventoryDialogBox.SetActive(true);
                inventoryState = InventoryState.Busy;
                InventoryDialogText.text = "Item cannot be used right now!";
                if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.X))
                {
                    InventoryDialogBox.SetActive(false);
                    inventoryState = InventoryState.Normal;
                }
            }
        }

        if (inventoryState == InventoryState.AreYouSure)
        {
            handleConfirmation();
        }

    }

    void handleConfirmation()
    {       
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (confirmSelection < 1)
            {
                confirmSelection++;
            }
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (confirmSelection > 0)
            {
                confirmSelection--;
            }
        }

        for (int i = 0; i < YesNoOptions.Count; i++)
        {
            if (i == confirmSelection)
            {
                YesNoOptions[i].color = highlightedColor;
            }
            else
            {
                YesNoOptions[i].color = Color.black;
            }
        }
 
        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (confirmSelection == 0)
            {
                // Use Item
               InventoryDialogText.text = "You used item";
            }
            else
            {
                inventoryState = InventoryState.Normal;
                InventoryDialogBox.SetActive(false);               
            }
            
        }


    }

    private ItemBase UpdateItemSelection(int currentSelection, List<TMP_Text> menuTexts)
    {
        var currentItem = new ItemBase();

        for (int i = 0; i < menuTexts.Count; i++)
        {
            if (i == currentSelection)
            {
                menuTexts[i].color = highlightedColor;
                // Load the name and icon from scriptable objects.
                currentItem = ((ItemBase)Resources.Load("Items\\" + menuTexts[i].text));
                CurrentItemDescription.text = currentItem.Description;
                CurrentItemIcon.GetComponent<Image>().sprite = currentItem.ImageSprite;
            }
            else
            {
                menuTexts[i].color = Color.black;
            }
        }
        
        handleScrolling();
        return currentItem;
    }

    void handleScrolling()
    {
        float scrollPosition = Mathf.Clamp(currentItemSelection - ItemsInViewport / 2, 0 ,currentItemSelection) * ItemUIHeight;

        ItemListRect.localPosition = new Vector2(ItemListRect.localPosition.x, scrollPosition);

    }


}
