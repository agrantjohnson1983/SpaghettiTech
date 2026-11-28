using System.Collections;
using UnityEngine;


public class sCablePlug : sInteractive, iPluggable, iClickable
{
    //public GameObject canvasUI;

    //Collider collider;

    sCablePlug cablePlugOtherEnd;

    sCableSegmentHandler cableSegmentHandler;
    //sCable cable;

    public Sprite _connectionSprite;

    public bool _isInput;

    bool _isPluggedIn;

    bool _isAvailableToPlugIn;

    public bool IsAvailableToPlugIn
    {
        get
        {
            return _isAvailableToPlugIn;
        }

        set
        {
            _isAvailableToPlugIn = value;
        }
    }

    //ConfigurableJoint joint;

    sConnectionSupply supply;
    sConnectionSource source;

    public GameObject plugObj
    {
        get
        {
            return this.gameObject;
        }

        set
        {
            //plugObj = value;
        }
    }

    public Sprite connectionSprite
    {
        get
        {
            return _connectionSprite;
        }
        set
        {
            _connectionSprite = value;
        }
    }

    public bool IsPluggedIn
    {
        get
        {
            return _isPluggedIn;
        }
        set
        {
            _isPluggedIn = value;
        }
            
    }

    public bool IsInput
    {
        get
        {
            return _isInput;
        }

        set
        {
            _isInput = value;
        }
    }

    public ePlugType TypePlug
    {   get
        {
            return _typePlug;
        }

        set
        {
            _typePlug = value;
        }
    }

    public float _unplugCooldownTime = 3f;
    public float UnplugCooldownTime { get { return _unplugCooldownTime; } set { _unplugCooldownTime = value; } }

    // What this end switched on when the cable became fully connected, so
    // unplugging either end can switch it back off
    sConnectionSupply poweredSupply;
    sConnectionSource drainedSource;
    float drainedPower;
    string completedObjective;

    // the plug's parent at start - simple plug sources reparent it
    Transform originalParent;

    bool isUnplugCoolingDown = false;

    public float disconnectForce = 50f;

    public ePlugType _typePlug;

    public GameObject connectionUI;

    //public string objectiveName;

    public eGigDept department;

    // Start is called before the first frame update
    public override void Start()
    {
        base.Start();
        //cable = GetComponentInParent<sCable>();
        IsPluggedIn = false;

        IsAvailableToPlugIn = false;

        //collider = GetComponent<Collider>();

        cableSegmentHandler = GetComponentInParent<sCableSegmentHandler>();

        originalParent = transform.parent;

        connectionUI.SetActive(false);
        //joint = GetComponent<ConfigurableJoint>();
    }

    sDepartmentManager GetDepartmentManager()
    {
        switch (department)
        {
            case eGigDept.Rigging: return sRiggingManager.riggingMangerGlobal;
            case eGigDept.Audio: return sAudioManager.audioManagerGlobal;
            case eGigDept.Power: return sPowerManager.powerManagerGlobal;
        }

        return null;
    }

    // Adds (or with -1, removes) progress on this plug's department objective.
    // Goes through the department so progress and the UI update.
    void ChangeObjective(string _objectiveName, int _amount)
    {
        if (string.IsNullOrEmpty(_objectiveName))
            return;

        sDepartmentManager departmentManager = GetDepartmentManager();

        if (departmentManager == null)
        {
            Debug.LogWarning("No " + department + " department in this scene for objective " + _objectiveName);
            return;
        }

        departmentManager.AddObjectiveProgress(_objectiveName, _amount);
    }

    // Checks if the plug type in argument is same as this cable plug - return true if so
    public bool CheckIfCorrectConnection(ePlugType _type)
    {
        if (_type == TypePlug)
        {
            //soText.SpawnTextPopup(this.transform, "CORRECT CONNECTION TYPE", 12);

            return true;
        }

        else
        {
            // Spawns a text popup displaying that the connection type is wrong
            if(soText != null)
                soText.SpawnTextPopup(this.transform, "WRONG CONNECTION TYPE", 12);

            return false;
        }
    }

    // This gets called when a plug gets connected
    public void PlugConnect()
    {
        Debug.Log(this.gameObject.name + " is plugged in and connected");

        // Sets plug to be plugged in
        IsPluggedIn = true;

        //sPlayerCharacter.playerCharacterGlobal.ToggleMovement(true);

        // Checks if the other end of the cable is plugged in
        if(cablePlugOtherEnd.ReturnIsPluggedIn() == true)
        {
            //Debug.Log("Both cables are plugged in");

            // Sets the cables to complete - turns them green
            cableSegmentHandler.ConnectionComplete();

            if(soText != null)
                soText.SpawnTextPopup(this.gameObject.transform, "FULLY CONNECTED", 20);

            // sets the progress status
            //CompleteObjective();

            if (soAudio != null)
                soAudio.TriggerSFX("CablePlugFullyConnected");

            // Checks if there is a supply
            if (supply)
            {
                Debug.Log("Toggling supply objects on!");

                // Toggles on supply objects
                supply.TogglePoweredObjects(true);
                poweredSupply = supply;

                // drains power (the other end may be in a simple plug source with no meter)
                if (cablePlugOtherEnd.source != null)
                {
                    cablePlugOtherEnd.source.DrainPower(supply.powerDrainAmount);
                    drainedSource = cablePlugOtherEnd.source;
                    drainedPower = supply.powerDrainAmount;
                }

                // turns on connection UI
                connectionUI.SetActive(true);

                ChangeObjective(supply.objectiveName, 1);
                completedObjective = supply.objectiveName;
            }

            // Checks if the other end has a supply connection
            else if(cablePlugOtherEnd.supply)
            {
                // Toggles on other end supply objects on
                cablePlugOtherEnd.supply.TogglePoweredObjects(true);
                poweredSupply = cablePlugOtherEnd.supply;

                // drains power
                if(source != null)
                {
                    source.DrainPower(cablePlugOtherEnd.supply.powerDrainAmount);
                    drainedSource = source;
                    drainedPower = cablePlugOtherEnd.supply.powerDrainAmount;
                }

                // turns on connection UI
                connectionUI.SetActive(true);

                ChangeObjective(cablePlugOtherEnd.supply.objectiveName, 1);
                completedObjective = cablePlugOtherEnd.supply.objectiveName;
            }
        }

        else
        {
            //Debug.Log("One side of cable plugged in");

            // Sets cable to half plugged in - turns yellow
            cableSegmentHandler.HalfConnect();

            if (soText != null)
                soText.SpawnTextPopup(this.gameObject.transform, "HALF PLUGGED IN", 12);

            if (soAudio != null)
                soAudio.TriggerSFX("CablePlugHalfConnected");
        }

        if (soVFX != null)
            soVFX.Raise("Electric", this.transform.position, Quaternion.identity);

        // Destroys any grab joints from playerw
        DestroyGrabJoint();

        // Resets the player grab - this might be buggy?
        //GameManager.gm.ReturnCurrentPlayer().ReturnGrabController().GrabReset();
        
        //cable.ConnectionComplete(this, _transform);
    }

    // This gets called when a plug gets disconnected - TODO - might need a cooldown coroutine so plug doesn't get plugged right back in
    public void PlugDisconnect()
    {
        // Sets is plugged in to false
        //IsPluggedIn = false;
        //IsAvailableToPlugIn = false;

        //SetPlugAvailable(true);

        // Turns off connection UI
        connectionUI.SetActive(false);

        if (soAudio != null)
            soAudio.TriggerSFX("CablePlugDisconnect");

        // Checks if the other end is plugged in to know if cable is half or fully disconnected
        if (cablePlugOtherEnd.ReturnIsPluggedIn() == true)
        {
            Debug.Log("One side of cable plugged in");

            // Half connects the cable from being fully connected
            cableSegmentHandler.HalfConnect();

            if(soText != null)
                soText.SpawnTextPopup(this.gameObject.transform, "HALF PLUGGED IN", 12);
        }

        else
        {
            Debug.Log("Disconnecting Cables");
            
            // Fully disconnects the cable
            cableSegmentHandler.Disconnect();

            if(soText != null)
                soText.SpawnTextPopup(this.gameObject.transform, "DISCONNECTING CABLE", 12);
        }

        // Destroys the joint connecting the plug
        DestoryPlugJoint();

        // Sets the RB constraints to only freeze the rotation
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        // Shoots cable out - set to negative forward so it shoots backwards?
        rb.AddForce(this.gameObject.transform.forward + this.gameObject.transform.up * disconnectForce, ForceMode.Impulse);

        // Starts coroutine for unplug cooldown, so the plug doesn't get plugged in again immediatly and set as available
        StartCoroutine(UnplugCooldown(UnplugCooldownTime));
    }


    // This is used when unplugging a plug so that it doesn't immediatly get plugged back in
    IEnumerator UnplugCooldown(float _delayTime)
    {
        yield return new WaitForSeconds(_delayTime);

        //Debug.Log("Unplug delay has completed");

        IsPluggedIn = false;

        isUnplugCoolingDown = false;
    }

    // This will destroy fixed joints connected to player
    public void DestroyGrabJoint()
    {
        if (transform.parent != null && transform.parent.TryGetComponent<sCharacterGrabController>(out sCharacterGrabController _grabber))
            _grabber.GrabReset();

        if (TryGetComponent<FixedJoint>(out FixedJoint joint))
            Destroy(joint);
        else
            Debug.Log("Trying to destroy fixed joint, but there ain't nun");

        
    }

    // Destorys the plugs joint if there is one
    public void DestoryPlugJoint()
    {
        // Gets the reference on this gameObject to a hinge joint if there is one
        if (TryGetComponent<HingeJoint>(out HingeJoint joint))
            Destroy(joint);

        else
            Debug.Log("Trying to destroy hinge joint, but there ain't nun!");
    }

    // Returns a bool if the plug is plugged in or not
    public bool ReturnIsPluggedIn()
    {
        return IsPluggedIn;
    }

    // Sets the plug of the other end
    public void SetPlugOtherEnd(sCablePlug _cablePlug)
    {
        cablePlugOtherEnd = _cablePlug;
    }

    // This gets used to set the plug as available so it can be seen in the connections available panel
    public void SetPlugAvailable(bool _isAvailableToPlugIn)
    {
        // plugs cable in and sets it to a joint
        if(_isAvailableToPlugIn)
        {
            //Debug.Log("Setting Plug Available and Connected to Joint");

            IsAvailableToPlugIn = true;

            connectionUI.SetActive(true);

            //transform.parent = _sourceToConnectObj.transform;

            //rb.constraints = RigidbodyConstraints.FreezeAll;

            rb.velocity = Vector3.zero;

            //joint.connectedBody = _sourceToConnectObj.GetComponent<Rigidbody>();

            CanBeGrabbed = false;

            if(soText != null)
                soText.SpawnTextPopup(this.gameObject.transform, "READY TO PLUG IN", 12);
        }

        // unplugs cable and shoots it out
        else
        {
            //Debug.Log("Plug Set to Not Available and Disonnecting");

            transform.parent = null;

            connectionUI.SetActive(false);

            //joint.connectedBody = null;

            //rb.AddForce(-this.gameObject.transform.forward * 10, ForceMode.Impulse);

            CanBeGrabbed = true;
        }
    }

    // This gets used to set the connection source/supply for the plug that gets connected
    public void SetConnection(GameObject _connectionToSet, float _powerDrainAmount)
    {
        Debug.Log("Setting connection from " + this.gameObject + " to " + _connectionToSet);


        if(_connectionToSet.TryGetComponent<sConnectionSource>(out sConnectionSource _source))
        {
            Debug.Log("Setting connection source");
            source = _source;

            source.DrainPower(_powerDrainAmount);
        }

        else if(_connectionToSet.TryGetComponent<sConnectionSupply>(out sConnectionSupply _supply))
        {
            Debug.Log("Setting connection supply");
            supply = _supply;

            PlugConnect();
        }

        else
        {
            Debug.Log("Attempted SetConnection on CablePlug didn't work - No source or supply found");
        }
    }

    // Clicking a plug that is in something (a channel, a supply, a simple
    // plug source) or waiting on a source unplugs it
    public void OnClick()
    {
        if (IsPluggedIn || IsAvailableToPlugIn)
            Unplug();
        else
            Debug.Log("Cable Plug was clicked that is not plugged in");
    }

    // Fully releases this plug: turns off whatever the cable was powering,
    // frees the channel/source/supply it was in, and pops it out
    public void Unplug()
    {
        if (!IsPluggedIn && !IsAvailableToPlugIn)
            return;

        // already popping out - ignore extra clicks
        if (isUnplugCoolingDown)
            return;

        isUnplugCoolingDown = true;

        // counts as plugged in until the cooldown ends, so the source or supply
        // it bounces off cannot grab it straight back
        IsPluggedIn = true;

        // the power record can live on either end - whichever end finished the connection
        PowerOffCable();

        if (cablePlugOtherEnd != null)
            cablePlugOtherEnd.PowerOffCable();

        if (source != null)
        {
            // off the source's waiting list (and its button), and out of its channel
            source.RemovePluggable(this.gameObject);

            if (source.ReturnConnectionPlate() != null)
                source.ReturnConnectionPlate().DisconnectChannel(this.gameObject);

            source = null;
        }

        if (supply != null)
        {
            // lets the supply take a plug again
            supply.ReleasePlug();

            supply = null;
        }

        IsAvailableToPlugIn = false;

        CanBeGrabbed = true;

        // simple plug sources parent the plug to themselves - put it back
        if (transform.parent != originalParent)
            transform.parent = originalParent;

        // visuals, joint, pop out, cooldown before it can plug in again
        PlugDisconnect();
    }

    // Turns off what this end switched on when the cable became fully connected
    public void PowerOffCable()
    {
        if (poweredSupply != null)
        {
            poweredSupply.TogglePoweredObjects(false);
            poweredSupply = null;
        }

        if (drainedSource != null)
        {
            drainedSource.RestorePower(drainedPower);
            drainedSource = null;
            drainedPower = 0f;
        }

        if (!string.IsNullOrEmpty(completedObjective))
        {
            ChangeObjective(completedObjective, -1);
            completedObjective = null;
        }
    }

    public override void OnSelect(sPlayerCharacter _player)
    {
        if (IsPluggedIn || !CanBeGrabbed)
            return;

        base.OnSelect(_player);

        //Debug.Log("Plug was selected: " + this);
    }

    /*
    public void SendInputConnection(sPowerSource _powerSource)
    {
        //cable.ConnectSourceInput(_powerSource);
    }

    public void SendOututConnection(sPowerSupply _powerSupply)
    {
        //cable.ConnectSupplyOutput(_powerSupply);
    }
    */


}
