using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorObjects
{
    private Floor floor;
    private Vector3 switchPosition;
    private Vector3 chestPosition;
    bool switchUsed;
    bool floorVisited;
    bool chestOnFloor;
    bool chestOpened;

    public Floor Floor { get { return floor; } set { floor = value; } }
    public Vector3 SwitchPosition { get { return switchPosition; } set { switchPosition = value; } }
    public Vector3 ChestPosition { get { return chestPosition; } set { chestPosition = value; } }
    public bool SwitchUsed { get { return switchUsed; } set { switchUsed = value; } }
    public bool FloorVisited { get { return floorVisited; } set { floorVisited = value; } }
    public bool ChestOnFloor { get { return chestOnFloor; } set { chestOnFloor = value; } }
    public bool ChestOpened { get { return chestOpened; } set { chestOpened = value; } }

    public FloorObjects(Floor currentFloor, Vector3 switchPosition, bool Used, bool floorVisited)
    {
        Floor = currentFloor;
        SwitchPosition = switchPosition;
        SwitchUsed = Used;
        FloorVisited = floorVisited;
        ChestOnFloor = false;
        chestOpened = false;
    }




}
