using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI;

public class InventoryDisplay : MonoBehaviour
{
    [SerializeField] Color highlightedColor;
    [SerializeField] PlayerController player;
    [SerializeField] GameObject CurrentItemIcon;
    [SerializeField] TMP_Text CurrentItemDescription;
    [SerializeField] GameObject ItemUI;
    [SerializeField] GameObject ItemList;


    bool canUseItem;

    int confirmSelection;
    int currentItemSelection;
    List<TMP_Text> itemMenuTexts;
    RectTransform ItemUIRectTransform;
    RectTransform ItemListRect;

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

    public ItemBase HandleItemSelection()
    {
        ItemBase selectedItemBase = new ItemBase();

        if (ItemUI.transform.Find("ItemName").GetComponent<TMP_Text>().text != "You have no items!")
        {
            selectedItemBase = UpdateItemSelection(currentItemSelection, itemMenuTexts);
        }

        if (Input.GetKeyDown(KeyCode.DownArrow) && itemMenuTexts.Count > 1)
        {
            if (currentItemSelection < 1)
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
        return selectedItemBase;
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
