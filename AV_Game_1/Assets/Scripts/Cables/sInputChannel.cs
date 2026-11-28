using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// One channel on a connection plate. Remembers the plug patched into it.
public class sInputChannel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // the plug patched into this channel (null when empty)
    GameObject connectedPlug = null;

    int channelNumber;

    bool isConnected;

    public Image channelImage;

    public TMP_Text channelText;

    Sprite connectedImage, disconnectedImage;

    bool isBeingSelected = false;

    uConnectionPlate connectionPlate;
    uConnectionsAvailablePanel connectionAvailablePanel;

    [Header("Input")]
    [SerializeField] private InputActionReference cableSelect;

    // Start is called before the first frame update
    void Start()
    {
        isConnected = false;

        connectionPlate = GetComponentInParent<uConnectionPlate>();
    }

    // This gets used to set a channel after it gets spawned
    public void SetChannel(int _channelNumber, Sprite _connectedSprite, Sprite _disconnectedSprite, string _channelName, uConnectionsAvailablePanel _connectionsAvailablePanel)
    {
        channelNumber = _channelNumber;

        connectedImage = _connectedSprite;

        disconnectedImage = _disconnectedSprite;

        channelText.text = _channelName;

        channelImage.sprite = disconnectedImage;

        connectionAvailablePanel = _connectionsAvailablePanel;
    }

    // The plug patched into this channel, or null
    public GameObject ReturnPlug()
    {
        return connectedPlug;
    }

    // Clicking a patched channel unplugs its plug - same as clicking the plug
    public void OnClick()
    {
        if (isConnected && connectedPlug != null && connectedPlug.TryGetComponent<iPluggable>(out iPluggable pluggable))
            pluggable.Unplug();
    }

    private void Update()
    {
        // Mouse released over this channel while dragging a line - patch the plug in
        if(Mouse.current.leftButton.wasReleasedThisFrame && isBeingSelected)
        {
            isBeingSelected = false;

            ToggleConnection(true);
        }
    }

    // Highlights the channel while a line is being dragged over it
    public void OnPointerEnter(PointerEventData eventData)
    {
        if(connectionAvailablePanel.ReturnIsClickingConnectionAvailable() == true && !isConnected)
        {
            channelImage.color = Color.green;

            isBeingSelected = true;

            connectionAvailablePanel.ChangeLineColor(Color.green);
        }
    }

    // This gets called when the mouse exits the button - Just used for deselecting
    public void OnPointerExit(PointerEventData eventData)
    {
        if(eventData.fullyExited && !isConnected)
        {
            channelImage.color = Color.white;

            isBeingSelected = false;

            connectionAvailablePanel.ChangeLineColor(Color.magenta);
        }
    }

    public void OnDisable()
    {
        if(!isConnected)
        {
            channelImage.color = Color.white;

            isBeingSelected = false;
        }
    }

    // Patches (true) or frees (false) this channel. Freeing only updates the
    // channel - the plug itself is released by iPluggable.Unplug, which calls
    // back into the plate to free this channel.
    public void ToggleConnection(bool _isConnected)
    {
        if (!_isConnected)
        {
            isConnected = false;

            connectedPlug = null;

            channelImage.sprite = disconnectedImage;

            channelImage.color = Color.white;

            return;
        }

        // the plug being dragged from the connections available panel
        GameObject plug = connectionAvailablePanel.ReturnTempPlug();

        if (plug == null)
        {
            channelImage.color = Color.white;
            return;
        }

        isConnected = true;

        connectedPlug = plug;

        channelImage.sprite = connectedImage;

        channelImage.color = Color.yellow;

        // moves the plug into this channel and plugs it in
        connectionPlate.OnClickConnect(this, plug);

        // removes the plug's button from the connections available panel
        connectionAvailablePanel.SetButtonConnected(plug);

        // the plug is patched now, so it is no longer waiting on the source
        connectionPlate.ReturnConnectionSource().RemovePluggable(plug);
    }

    public bool ReturnIsConnected()
    {
        return isConnected;
    }
}
