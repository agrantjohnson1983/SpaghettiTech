using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// The patch panel on a connection source. Each channel remembers the plug
// patched into it, so channels are found by plug, never by index.
public class uConnectionPlate : MonoBehaviour
{
    sConnectionSource connectionSource;

    uConnectionsAvailablePanel connectionsAvailablePanel;

    public GameObject pConnectionChannel;

    public int numberOfChannels;

    public Sprite connectedSprite, disconnectedSprite;

    List<sInputChannel> inputChannelList = new List<sInputChannel>();

    // Start is called before the first frame update
    void Start()
    {
        inputChannelList = new List<sInputChannel>();

        for (int i = 0; i < numberOfChannels; i++)
        {
            // spawns an input channel and gets a reference to it
            sInputChannel _tempInputChannel = Instantiate(pConnectionChannel, this.transform).GetComponent<sInputChannel>();

            // using i to set channel names
            _tempInputChannel.SetChannel(i, connectedSprite, disconnectedSprite, (i+1).ToString(), connectionsAvailablePanel);

            inputChannelList.Add(_tempInputChannel);
        }
    }

    // Sets the connection source to argument given
    public void SetSource(sConnectionSource _source)
    {
        connectionSource = _source;
    }

    // Sets the connections available panel to the argument given
    public void SetConnectionsAvailablePanel(uConnectionsAvailablePanel _connectionAvail)
    {
        connectionsAvailablePanel = _connectionAvail;
    }

    // Called by an input channel when a plug is dropped on it - moves the plug
    // into the channel and plugs it in
    public void OnClickConnect(sInputChannel _channel, GameObject _plug)
    {
        if (_channel == null || _plug == null)
            return;

        iPluggable pluggable = _plug.GetComponent<iPluggable>();

        if (pluggable == null)
            return;

        // This gives the plug a reference to the connection source
        pluggable.SetConnection(connectionSource.gameObject, 0f);

        // This connects the plug script
        pluggable.PlugConnect();

        // Destroys the joint that held it on the source
        if (_plug.TryGetComponent<sCablePlug>(out sCablePlug cablePlug))
            cablePlug.DestoryPlugJoint();

        // Moves the plug to the channel and locks it there
        _plug.transform.position = _channel.transform.position;

        if (_plug.TryGetComponent<Rigidbody>(out Rigidbody plugRb))
            plugRb.constraints = RigidbodyConstraints.FreezeAll;
    }

    // Frees whichever channel holds this plug. Called when the plug is unplugged.
    public void DisconnectChannel(GameObject _plug)
    {
        foreach (sInputChannel channel in inputChannelList)
        {
            if (channel != null && channel.ReturnPlug() == _plug)
                channel.ToggleConnection(false);
        }

        if (!ReturnHasAPlugPlugged() && connectionSource != null)
            connectionSource.OnPlateEmpty();
    }

    public uConnectionsAvailablePanel ReturnConnectionAvailablePanel()
    {
        return connectionsAvailablePanel;
    }

    // True if any channel has a plug patched in
    public bool ReturnHasAPlugPlugged()
    {
        foreach (sInputChannel channel in inputChannelList)
        {
            if (channel != null && channel.ReturnIsConnected())
                return true;
        }

        return false;
    }

    public sConnectionSource ReturnConnectionSource()
    {
        return connectionSource;
    }
}
