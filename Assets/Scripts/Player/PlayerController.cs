using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{


    [SerializeField] string playerName;
    

    public float moveSpeed;
    public LayerMask solidObjectsLayer;
    public bool RandomEncounterActive;
    public LayerMask BossLayer;
    public List<ItemSlot> PlayerInventory;
    public Player player;
    public EquipmentManager equipmentManager;


    public event Action<bool> OnEncounter;

    private bool isMoving;
    private Vector2 input;
    private Animator animator;
    
    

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
        RandomEncounterActive = false;
        equipmentManager.Equip((Equipment)Resources.Load("Items\\WoodenSword"), this);
        equipmentManager.Equip((Equipment)Resources.Load("Items\\LeatherArmour"), this);
    }


    public void HandleUpdate()
    {
        if (!isMoving)
        {
            input.x = Input.GetAxisRaw("Horizontal");
            input.y = Input.GetAxisRaw("Vertical");

            // Remove diagonal movement.
            if (input.x != 0)
            {
                input.y = 0;
            }

            if (input != Vector2.zero)
            {
                animator.SetFloat("moveX",input.x);
                animator.SetFloat("moveY",input.y);

                var targetPos = transform.position;
                targetPos.x += input.x;
                targetPos.y += input.y;
                if (IsWalkable(targetPos) == true)
                {
                    StartCoroutine(Move(targetPos));
                }
            }

        }
        animator.SetBool("isMoving", isMoving);
    }

    IEnumerator Move(Vector3 targetPos)
    {
        isMoving = true;

        while ((targetPos - transform.position).sqrMagnitude > Mathf.Epsilon && (targetPos - transform.position).sqrMagnitude < 2 && isMoving )
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
            yield return null;
        }
        transform.position = targetPos;

        isMoving = false;

        CheckForEncounters();
    }

    public IEnumerator Teleport(Vector3 targetPos)
    {
        isMoving = false;
        yield return new WaitForSeconds(0.3f);
        animator.SetBool("isMoving", false);
        transform.position = targetPos;
        yield return null;       
    }

    private void CheckForEncounters()
    {
        if (RandomEncounterActive)
        {
            if (UnityEngine.Random.Range(1, 101) <= 10)
            {
                animator.SetBool("isMoving", false);
                OnEncounter(false);
            }
        }

    }
    private bool IsWalkable(Vector3 targetPos)
    {
        if (Physics2D.OverlapCircle(targetPos, 0.3f, solidObjectsLayer) != null)
        {
            return false;
        }
        return true;      
    }

    // Probably would be a bool that returns a false if unable to add item in a real game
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
