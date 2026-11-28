using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// A connection source (distro, snake, etc). Input-end plugs that bump into it
// wait in pluggableList until the player patches them to a channel on the
// connection plate. Everything is tracked by the plug object itself - there
// are no indexes to keep in sync between the source, panels and channels.
public class sConnectionSource : MonoBehaviour
{
    public ePlugType typeOfConnection;

    bool connectionCanvasOpen = false;
    bool connectionAvailableCanvasOpen = false;

    // connection plate image - this shows the type of connection
    public Sprite connectionPlateImage;

    // prefabs for connection panel and connection avail panel
    public GameObject pConnectionPanel, pConnectionAvailablePanel;

    // this holds all the connections for receiving the source
    uConnectionPlate connectionPlate;

    // this panel shows the "connections available" which spawns an image you click and drag to the connection plate
    // and a line renderer follows
    uConnectionsAvailablePanel connectionsAvailablePlate;

    // plugs that are resting on the source waiting to be patched to a channel
    [HideInInspector] public List<GameObject> pluggableList = new List<GameObject>();

    Rigidbody rb;

    public Transform connectionsPlateTransforms;

    public SO_Text soText;

    sPlayerCharacter playerRef = null;

    // METER - this can be used for a variety of devices
    public float meterTotal = 100f;

    float meterCurrent;

    public Image meterUI;

    // Start is called before the first frame update
    void Start()
    {
        meterCurrent = meterTotal;

        UpdateMeterUI(meterCurrent);

        if (pluggableList == null)
            pluggableList = new List<GameObject>();

        SpawnConnectionsAvailablePanel();

        SpawnConnectionPlate();

        rb = GetComponent<Rigidbody>();
    }

    void UpdateMeterUI(float _currentPower)
    {
        if (meterUI != null && meterTotal > 0f)
            meterUI.fillAmount = meterCurrent / meterTotal;
    }

    public void DrainPower(float _amount)
    {
        // TO DO - decide what happens when a source runs out of power
        meterCurrent = Mathf.Max(0f, meterCurrent - _amount);
        UpdateMeterUI(meterCurrent);
    }

    // Gives power back when a cable that was drawing from this source is unplugged
    public void RestorePower(float _amount)
    {
        meterCurrent = Mathf.Min(meterTotal, meterCurrent + _amount);
        UpdateMeterUI(meterCurrent);
    }

    // This spawns the connection plate which all of the input channels
    void SpawnConnectionPlate()
    {
        // spawns a connection panel prefab in the connectin plate transform
        GameObject tempObj = Instantiate(pConnectionPanel, connectionsPlateTransforms);

        // gets a reference to the connection plate
        connectionPlate = tempObj.GetComponentInChildren<uConnectionPlate>();

        // Gives connectino plate a reference to this connection source
        connectionPlate.SetSource(this);

        // Turns off the connection plate
        connectionPlate.gameObject.transform.parent.gameObject.SetActive(false);

        if (connectionsAvailablePlate)
        {
            connectionsAvailablePlate.SetConnectionPlate(connectionPlate);
            connectionPlate.SetConnectionsAvailablePanel(connectionsAvailablePlate);
        }

        else
            Debug.LogWarning("No connections available plate");
    }

    // This spawns the connection available panel which shows connections that are avaiable when the have collided with the connection source
    void SpawnConnectionsAvailablePanel()
    {
        GameObject tempObj = Instantiate(pConnectionAvailablePanel, connectionsPlateTransforms);

        connectionsAvailablePlate = tempObj.GetComponent<uConnectionsAvailablePanel>();

        // Gives the connection available plate a reference to this connection source
        connectionsAvailablePlate.SetConnectionSource(this);

        connectionsAvailablePlate.gameObject.SetActive(false);
    }

    // This handles adding a joint to the plug object when it collides with the connection source
    public void ConnectPlugJoint(GameObject _plugObject)
    {
        // don't stack a second joint if this plug is already attached to this source
        foreach (HingeJoint existing in _plugObject.GetComponents<HingeJoint>())
        {
            if (existing.connectedBody == rb)
                return;
        }

        // adds joint to the plug object
        HingeJoint joint = _plugObject.AddComponent<HingeJoint>();

        // sets the joints connected body to this rigidbody
        joint.connectedBody = rb;
    }

    // Takes a plug off the waiting list - called when it gets patched to a
    // channel, or when the player pulls it off the source
    public void RemovePluggable(GameObject _plug)
    {
        pluggableList.RemoveAll(p => p == null || p == _plug);

        if (connectionsAvailablePlate != null)
            connectionsAvailablePlate.DisconnectPlug(_plug);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Checks for a pluggable interaface
        if (!collision.gameObject.TryGetComponent<iPluggable>(out iPluggable _pluggable))
            return;

        // Connection Source requires an input end that is not already plugged in, of the right type
        if (_pluggable.IsInput && !_pluggable.IsPluggedIn && _pluggable.CheckIfCorrectConnection(typeOfConnection))
        {
            // already waiting here - nothing to do (plugs bounce and re-collide)
            if (pluggableList.Contains(collision.gameObject))
                return;

            // Connects joint to plug securing it's position
            ConnectPlugJoint(collision.gameObject);

            // adds plug to list of plugs available
            pluggableList.Add(collision.gameObject);

            // gives the pluggable a reference to this source
            _pluggable.SetConnection(this.gameObject, 0f);

            // sets plug to available for plugin
            _pluggable.SetPlugAvailable(true);

            // player is already standing here - show the new plug right away
            if (playerRef != null)
                OpenPanels();
        }

        else
        {
            if (!_pluggable.CheckIfCorrectConnection(typeOfConnection))
            {
                // Spawns a text message saying wrong type of connection
                if (soText != null)
                    soText.SpawnTextPopup(this.transform, "WRONG TYPE OF CONNECTION", 12);
            }

            else if (!_pluggable.IsInput)
            {
                // Spawns a text message saying wrong end of cable
                if (soText != null)
                    soText.SpawnTextPopup(this.transform, "WRONG END OF CABLE", 12);
            }
        }
    }

    // Opens the plate and the connections available panel, and refreshes the
    // panel's buttons from the waiting list
    void OpenPanels()
    {
        pluggableList.RemoveAll(p => p == null);

        if (pluggableList.Count <= 0)
            return;

        if (!connectionCanvasOpen)
        {
            connectionCanvasOpen = true;

            connectionPlate.gameObject.transform.parent.gameObject.SetActive(true);
        }

        if (!connectionAvailableCanvasOpen)
        {
            connectionAvailableCanvasOpen = true;

            connectionsAvailablePlate.gameObject.SetActive(true);
        }

        connectionsAvailablePlate.SetConnectionsAvailable(pluggableList);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent<sPlayerCharacter>(out sPlayerCharacter _player))
        {
            playerRef = _player;

            OpenPanels();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerRef = null;

            // The plate stays open while anything is patched into it
            if (connectionCanvasOpen && connectionPlate.ReturnHasAPlugPlugged() == false)
            {
                connectionCanvasOpen = false;

                connectionPlate.gameObject.transform.parent.gameObject.SetActive(false);
            }

            if (connectionAvailableCanvasOpen)
            {
                connectionAvailableCanvasOpen = false;

                connectionsAvailablePlate.gameObject.SetActive(false);
            }
        }
    }

    // Called by the plate when its last channel is unpatched. Hides it unless
    // the player is still standing at the source.
    public void OnPlateEmpty()
    {
        if (playerRef != null || !connectionCanvasOpen)
            return;

        connectionCanvasOpen = false;

        connectionPlate.gameObject.transform.parent.gameObject.SetActive(false);
    }

    // This returns a list of the pluggable game objects
    public List<GameObject> ReturnPluggableAvailableList()
    {
        return pluggableList;
    }

    // This returns a reference to the connection plate
    public uConnectionPlate ReturnConnectionPlate()
    {
        return connectionPlate;
    }

    // This returns a reference to the connection available panel
    public uConnectionsAvailablePanel ReturnConnectionAvailablePanel()
    {
        return connectionsAvailablePlate;
    }
}
