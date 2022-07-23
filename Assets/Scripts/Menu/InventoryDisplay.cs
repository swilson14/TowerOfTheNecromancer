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

    int currentItemSelection;
    List<GameObject> itemMenuSlots;
    RectTransform ItemUIRectTransform;
    RectTransform ItemListRect;

    const int ItemsInViewport = 6;


    public float ItemUIHeight;

    public void Awake()
    {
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
            // Player has a different number of item slots than last refresh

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
            itemMenuSlots[0].transform.Find("ItemName").GetComponent<TMP_Text>().color = Color.black;
            return -1;
        }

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


}
