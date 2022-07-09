using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum StairDirection
{
    Upstairs,
    Downstairs
}

public class FloorTransition : MonoBehaviour
{
    public event Action<StairDirection> ChangeFloor;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && this.gameObject.name == "Upstairs")
        {
            ChangeFloor(StairDirection.Upstairs);
        }
        else if (other.CompareTag("Player") && this.gameObject.name == "Downstairs")
        {
            ChangeFloor(StairDirection.Downstairs);
        }
    }

}
