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


    int currentItemSelection;
    List<TMP_Text> itemMenuTexts;

    public void Awake()
    {
        currentItemSelection = 0;
        LoadPlayerInventory();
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
        if (Input.GetKeyDown(KeyCode.DownArrow))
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

        if (ItemUI.transform.Find("ItemName").GetComponent<TMP_Text>().text != "You have no items!")
        {
            UpdateMenuSelection(currentItemSelection, itemMenuTexts);
        }
       
    }

    private void UpdateMenuSelection(int currentSelection, List<TMP_Text> menuTexts)
    {
        for (int i = 0; i < menuTexts.Count; i++)
        {
            if (i == currentSelection)
            {
                menuTexts[i].color = highlightedColor;
                // Load the name and icon from scriptable objects
                CurrentItemDescription.text = ((ItemBase)Resources.Load("Items\\"+ menuTexts[i].text)).Description;
                CurrentItemIcon.GetComponent<Image>().sprite = ((ItemBase)Resources.Load("Items\\" + menuTexts[i].text)).ImageSprite;
            }
            else
            {
                menuTexts[i].color = Color.black;
            }
        }
    }


}
