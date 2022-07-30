using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class Switch : MonoBehaviour
{
    [SerializeField] GameObject Upstairs;
    [SerializeField] Sprite UsedSwitch;
    [SerializeField] Sprite UnusedSwitch;

    SpriteRenderer switchImage;
    bool SwitchUsed;

    const int MinX = -6;
    const int MaxX = 6;

    const int MinY = -4;
    const int MaxY = 3;

    public List<FloorObjects> floorObjectList;

    public Floor currentFloor;

    private void Awake()
    {
        switchImage = GetComponent<SpriteRenderer>();
        SwitchUsed = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        FloorObjects floorObjects = floorObjectList.Find(s => s.Floor.Equals(currentFloor));
        if (other.CompareTag("Player") && SwitchUsed == false)
        {
            switchImage.sprite = UsedSwitch;
            SwitchUsed = true;
            Upstairs.SetActive(true);
            floorObjects.SwitchUsed = SwitchUsed;
        }
    }

    public bool ResetSwitch()
    {
        bool upstairsActive = true;

        FloorObjects floorObjects = floorObjectList.Find(s => s.Floor.Equals(currentFloor));
        SwitchUsed = floorObjects.SwitchUsed;
        
        if (!floorObjects.FloorVisited)
        {
            float newX = UnityEngine.Random.Range(MinX, MaxX) + 0.5f;
            float newY = UnityEngine.Random.Range(MinY, MaxY) + 0.5f;
            Vector3 newPosition = new Vector3(newX, newY, 0);
            floorObjects.SwitchPosition = newPosition;
        }
           
        if (!SwitchUsed)
        {
            switchImage.sprite = UnusedSwitch;
            upstairsActive = false;
        }
        else 
        {
            switchImage.sprite = UsedSwitch;          
        }
        gameObject.transform.position = floorObjects.SwitchPosition;
        return upstairsActive;
    }


}
