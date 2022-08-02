using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{


    [SerializeField] string playerName;
    [SerializeField] Rigidbody2D rb;

    public float moveSpeed;
    public LayerMask solidObjectsLayer;
    public bool RandomEncounterActive;

    public LayerMask BossLayer;
    public List<ItemSlot> PlayerInventory;
    public Player player;
    public EquipmentManager equipmentManager;


    public event Action<bool> OnEncounter;

    private Vector2 input;
    private Animator animator;
    private Vector2 oldPosition;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        equipmentManager = GetComponent<EquipmentManager>();
        player = new Player(playerName, equipmentManager);
        PlayerInventory = new List<ItemSlot>();

        ItemSlot slot = new ItemSlot((ItemBase)Resources.Load("Items\\SmallHealthPotion"),1);
        PlayerInventory.Add(slot);
    }

    // Start is called before the first frame update
    void Start()
    {
        RandomEncounterActive = true;
        equipmentManager.Equip((Equipment)Resources.Load("Items\\WoodenSword"), this);
        equipmentManager.Equip((Equipment)Resources.Load("Items\\LeatherArmour"), this);
    }


    public void HandleUpdate()
    {

        if (rb.position != oldPosition)
        {
            CheckForEncounters();
        }

        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");

        // Remove diagonal movement.
        if (input.x != 0)
        {
            input.y = 0;
        }

        if (input != Vector2.zero)
        {
            animator.SetFloat("moveX", input.x);
            animator.SetFloat("moveY", input.y);
        }

        animator.SetFloat("Speed", input.sqrMagnitude);

        rb.MovePosition(rb.position + input * moveSpeed * Time.fixedDeltaTime);

        oldPosition = rb.position;
    }

    public IEnumerator Teleport(Vector3 targetPos)
    {
        yield return new WaitForSeconds(0.3f);
        transform.position = targetPos;
        yield return null;       
    }

    private void CheckForEncounters()
    {
        if (RandomEncounterActive)
        {
            if (UnityEngine.Random.Range(1, 1001) <= 10)
            {
                OnEncounter(false);             
            }
        }
    }

    // Probably should be a bool that returns a false if unable to add item
    public void AddItemToInventory(ItemBase item, int quantity)
    {
        ItemSlot existingItem = PlayerInventory.Find(i => i.Item == item);

        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else 
        {
            PlayerInventory.Add(new ItemSlot(item, quantity));
        }
    }



}
