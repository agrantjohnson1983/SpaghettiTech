using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sConnectionLineRenderer : MonoBehaviour
{
    LineRenderer lr;

    GameObject startObj = null;
    GameObject endObj = null;

    // The plug this line belongs to - lines are found by plug, not by index
    GameObject plug = null;

    public GameObject Plug => plug;

    // Start is called before the first frame update
    void Start()
    {
        lr = GetComponent<LineRenderer>();

        lr.positionCount = 2;

        lr.enabled = false;
    }

    // This gets called after this object is spawned and sets the start and end obj
    public void SetConnectionObjects(GameObject _startObj, GameObject _endObj, GameObject _plug)
    {
        if (lr == null)
            lr = GetComponent<LineRenderer>();

        lr.enabled = true;

        startObj = _startObj;

        endObj = _endObj;

        plug = _plug;
    }

    // Update is called once per frame
    void Update()
    {
        // quick null check for start and end obj
        if(startObj && endObj)
        {
            // start point - should be a connection available button
            lr.SetPosition(0, startObj.transform.position);

            // end point - should be the channel button
            lr.SetPosition(1, endObj.transform.position);
        }
    }
}
