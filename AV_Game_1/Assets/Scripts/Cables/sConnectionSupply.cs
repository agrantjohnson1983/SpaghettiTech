using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class sConnectionSupply : MonoBehaviour
{
    public ePlugType connectionType;

    public GameObject[] connectionObjects;

    bool isConnected = false;

    bool isPluggedIn = false;

    Rigidbody rb;

    public float powerDrainAmount = 10f;

    public Transform plugInTransform;

    public Vector3 connectionOffset = new Vector3(1, 0, 0);

    public string objectiveName;

    public Vector3 rotOffset;

    public UnityEvent connectionEvent;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Turns off connection objects at start
        if(connectionObjects != null)
        TogglePoweredObjects(false);
    }

    public bool TryConnectPLug(GameObject _pluggableObj)
    {
        iPluggable _pluggable;

        _pluggable = _pluggableObj.GetComponent<iPluggable>();

        // Checks plug type and if input or output.  Supply requires an OUTPUT.  Also checks if the type is correct.
        if(_pluggable.TypePlug == connectionType && !_pluggable.IsInput && !isConnected)
        {
            Debug.Log("Setting connection for " + this.gameObject.name);

            // Changes is connected to TRUE
            isConnected = true;

            // Sets the connectinon supply in the pluggable
            _pluggable.SetConnection(this.gameObject, powerDrainAmount);

            // Connects the pluggable game object by a joint
            

            //_plugCable.PlugConnect()

            // Toggles objects on
            //TogglePoweredObjects(isConnected);
        }

        else
        {
            // Changes is connected to FASE if the plug type is wrong or if the wrong side of cable tries to connect
            Debug.Log("Wrong connection type or wrong end of calbe trying to connect");
            isConnected = false;
        }

        return isConnected;
    }

    // Called by the plug when it is unplugged - frees this supply for another plug.
    // The plug turns the powered objects off itself (see sCablePlug.PowerOffCable).
    public void ReleasePlug()
    {
        isConnected = false;

        isPluggedIn = false;
    }

    // This gets called when a plug gets connected and turns on/off connection objects based on the argument given
    public void TogglePoweredObjects(bool _hasPower)
    {
        if (connectionObjects != null)
        {
            for (int i = 0; i < connectionObjects.Length; i++)
            {
                if (connectionObjects[i] != null)
                    connectionObjects[i].SetActive(_hasPower);
            }
        }

        /*switch(connectionType)
        {

        }*/

        if(_hasPower)
        {
            connectionEvent?.Invoke();
        }
    }

    // This handles adding a joint to the plug object when it collides with the connection source
    public void ConnectPlugJoint(GameObject _plugObject)
    {
        Debug.Log("Adding fixed joint to " + _plugObject.name);

        HingeJoint joint;

        joint = _plugObject.AddComponent<HingeJoint>();

        joint.connectedBody = rb;

       
    }

    private void OnTriggerEnter(Collider other)
    {
        // Checks for a plug interface, that this supply is free, and that the plug
        // is not already plugged in (or still in its unplug cooldown)
        if (other.gameObject.TryGetComponent<iPluggable>(out iPluggable _pluggable) && !isPluggedIn && !_pluggable.IsPluggedIn)
        {
            Debug.Log("Cable Plug Detected");

            // This will try to connect the plug and return a bool if it was able to connect or not.  Sets is plugged in based on result.
            isPluggedIn = TryConnectPLug(other.gameObject);

            if (isPluggedIn)
            {
                Debug.Log("Cable Plugged In to " + this.gameObject.name);

                other.gameObject.transform.position = plugInTransform.position + connectionOffset;

                other.gameObject.transform.rotation = Quaternion.Euler(rotOffset);

                //collision.gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;

                ConnectPlugJoint(_pluggable.plugObj);
                // Sets the connection supply on the plug
                //_pluggable.SetConnection(this.gameObject);
            }

            else
            {
                Debug.Log(_pluggable + " did not work for " + this.gameObject.name);
            }
        }
    }


    private void OnCollisionEnter(Collision collision)
    {
        
    }
}
