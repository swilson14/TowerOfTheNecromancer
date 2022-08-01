using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class Chest : MonoBehaviour
{
    const int MinX = -6;
    const int MaxX = 6;
    const int MinY = -4;
    const int MaxY = 3;

    [SerializeField] GameObject DialogBox;
    [SerializeField] TMP_Text Textbox;
    [SerializeField] GameController gameController;
    [SerializeField] PlayerController playerController;
    [SerializeField] GameObject chest;
    [SerializeField] Sprite OpenedChest;
    [SerializeField] Sprite ClosedChest;

    private bool playerInRange;
    private bool chestUsed;
    private HealingItem smallHealthPotion;
    private Equipment IronSword;
    private Equipment IronArmour;
    SpriteRenderer chestImage;

    public List<FloorObjects> floorObjectList;
    public Floor currentFloor;

    private void Awake()
    {
        chestUsed = false;
        playerInRange = false;
        smallHealthPotion = (HealingItem)Resources.Load("Items\\SmallHealthPotion");
        IronSword = (Equipment)Resources.Load("Items\\IronSword");
        IronArmour = (Equipment)Resources.Load("Items\\IronArmour");
        chestImage = chest.GetComponent<SpriteRenderer>();
    }

    // Start is called before the first frame update
    void Start()
    {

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
                FloorObjects floorObjects = floorObjectList.Find(s => s.Floor.Equals(currentFloor));
                StartCoroutine(OpenChest());
                floorObjects.ChestOpened = true;
            }
        }
    }

    private IEnumerator OpenChest()
    {
        // Change to opened chest sprite
        chestImage.sprite = OpenedChest;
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
        int random = UnityEngine.Random.Range(0, 13);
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

    public void ResetChest()
    {
        FloorObjects floorObjects = floorObjectList.Find(s => s.Floor.Equals(currentFloor));

        chestUsed = floorObjects.ChestOpened;

        if (!floorObjects.FloorVisited)
        {
            bool spawnChest = false;
            int spawnChance = UnityEngine.Random.Range(1, 6);

            if (spawnChance == 1)
            {
               spawnChest = !gameController.chestSpawned;
            }

            if (spawnChest)
            {
                Vector3 switchPosition = floorObjects.SwitchPosition;
                Vector3 chestPosition = RandomChestPosition(switchPosition);
                chest.SetActive(true);
                floorObjects.ChestPosition = chestPosition;
                chestImage.sprite = ClosedChest;
                floorObjects.ChestOnFloor = true;
                gameController.chestSpawned = true;
            }
            else
            {
                chest.SetActive(false);
            }

        }
        else 
        {
            if (floorObjects.ChestOnFloor)
            {
                chest.SetActive(true);
                if (floorObjects.ChestOpened)
                {
                    chestImage.sprite = OpenedChest;
                }
                else
                {
                    chestImage.sprite = ClosedChest;
                }
            }
            else 
            {
                chest.SetActive(false);
            }
        }

        chest.transform.position = floorObjects.ChestPosition;
        floorObjects.FloorVisited = true;
    }

    private Vector3 RandomChestPosition(Vector3 switchPosition)
    {
        Vector3 result = new Vector3();
        float newX = UnityEngine.Random.Range(MinX, MaxX) + 0.5f;
        float newY = UnityEngine.Random.Range(MinY, MaxY) + 0.5f;
        Vector3 chestPosition = new Vector3(newX, newY, 0);
        if (chestPosition != switchPosition)
        {
            return chestPosition;
        }
        else 
        {
            result = RandomChestPosition(switchPosition);
        }

        return result;
    }
}
