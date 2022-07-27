using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Chest : MonoBehaviour
{
    [SerializeField] GameObject DialogBox;
    [SerializeField] TMP_Text Textbox;
    [SerializeField] GameController gameController;
    [SerializeField] PlayerController playerController;

    private bool playerInRange;
    private bool chestUsed;
    private HealingItem smallHealthPotion;
    private Equipment IronSword;
    private Equipment IronArmour;

    // Start is called before the first frame update
    void Start()
    {
        chestUsed = false;
        playerInRange = false;
        smallHealthPotion = (HealingItem)Resources.Load("Items\\SmallHealthPotion");
        IronSword = (Equipment)Resources.Load("Items\\IronSword");
        IronArmour = (Equipment)Resources.Load("Items\\IronArmour");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z) && playerInRange && gameController.gameState == GameState.Explore)
        {
            if (DialogBox.activeInHierarchy)
            {
                DialogBox.SetActive(false);
            }
            else if (!chestUsed)
            {
                StartCoroutine(OpenChest());
            }
        }
    }

    private IEnumerator OpenChest()
    {
        // Change to opened chest sprite
        gameController.gameState = GameState.WaitForDialog;
        DialogBox.SetActive(true);

        ItemBase chestItem = RandomChestItem();

        // Display Text
        Textbox.text = $"You obtained {chestItem.Name}!";
        yield return new WaitForSeconds(1f);
        // Give the player an item
        playerController.AddItemToInventory(chestItem, 1);


        DialogBox.SetActive(false);
        chestUsed = true;
        gameController.gameState = GameState.Explore;
        yield return null;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    private ItemBase RandomChestItem()
    {
        ItemBase chestItem;
        int random = Random.Range(0, 13);
        if (random < 11)
        {
            chestItem = smallHealthPotion;
        }
        else if (random == 11)
        {
            chestItem = IronArmour;
        }
        else 
        {
            chestItem = IronSword;
        }
        return chestItem;

    }


}
