using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorSwitch
{
    private Floor floor;
    private Vector3 position;
    bool used;
    bool floorVisited;

    public Floor Floor { get { return floor; } set { floor = value; } }
    public Vector3 Position { get { return position; } set { position = value; } }
    public bool Used { get { return used; } set { used = value; } }

    public bool FloorVisited { get { return floorVisited; } set { floorVisited = value; } }

    public FloorSwitch(Floor currentFloor, Vector3 currentPosition, bool currentStatus, bool floorVisited)
    {
        Floor = currentFloor;
        Position = currentPosition;
        Used = currentStatus;
        FloorVisited = floorVisited;
    }




}
