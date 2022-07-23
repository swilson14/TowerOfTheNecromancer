using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class Switch : MonoBehaviour
{
    [SerializeField] GameObject Upstairs;
    [SerializeField] Sprite UsedSwitch;
    [SerializeField] Sprite UnusedSwitch;

    SpriteRenderer image;
    bool SwitchUsed;

    const int MinX = -6;
    const int MaxX = 6;

    const int MinY = -4;
    const int MaxY = 3;

    List<FloorSwitch> floorSwitches;

    public Floor currentFloor;
    public Floor[] floors;

    private void Awake()
    {
        image = GetComponent<SpriteRenderer>();
        SwitchUsed = false;
        floorSwitches = new List<FloorSwitch>();
        floors = (Floor[])Enum.GetValues(typeof(Floor));
        currentFloor = Floor.Basement;
        foreach (Floor f in floors)
        {
            if (f == Floor.Basement)
            {
                floorSwitches.Add(new FloorSwitch(f, gameObject.transform.position, false, true));
            }
            else
            {

                floorSwitches.Add(new FloorSwitch(f, gameObject.transform.position, false, false));
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        FloorSwitch floorSwitch = floorSwitches.Find(s => s.Floor.Equals(currentFloor));
        if (other.CompareTag("Player") && SwitchUsed == false)
        {
            image.sprite = UsedSwitch;
            SwitchUsed = true;
            Upstairs.SetActive(true);
            floorSwitch.Used = SwitchUsed;
        }
    }

    public bool ResetSwitch()
    {
        bool upstairsActive = true;

        FloorSwitch floorSwitch = floorSwitches.Find(s => s.Floor.Equals(currentFloor));
        SwitchUsed = floorSwitch.Used;
        
        if (!floorSwitch.FloorVisited)
        {
            float newX = UnityEngine.Random.Range(MinX, MaxX) + 0.5f;
            float newY = UnityEngine.Random.Range(MinY, MaxY) + 0.5f;
            Vector3 newPosition = new Vector3(newX, newY, 0);
            floorSwitch.Position = newPosition;
        }
           
        if (!SwitchUsed)
        {
            image.sprite = UnusedSwitch;
            upstairsActive = false;
        }
        else 
        {
            image.sprite = UsedSwitch;          
        }
        gameObject.transform.position = floorSwitch.Position;
        floorSwitch.FloorVisited = true;
        return upstairsActive;
    }


}
