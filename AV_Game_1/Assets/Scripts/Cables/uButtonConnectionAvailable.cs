using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

// One button in the connections available panel. It stands for one plug
// waiting on the source - drag from it to a channel to patch that plug.
public class uButtonConnectionAvailable : MonoBehaviour, IPointerDownHandler
{
    public Image connectionImage;
    public TMP_Text connectionNumberText;

    Image backgroundImage;

    // the plug this button stands for
    GameObject plug;

    public GameObject Plug => plug;

    uConnectionsAvailablePanel connectionsAvailablePanel;

    void Start()
    {
        connectionsAvailablePanel = GetComponentInParent<uConnectionsAvailablePanel>();

        backgroundImage = GetComponent<Image>();

        backgroundImage.color = Color.green;
    }

    // Sets the button's image and label, and the plug it stands for
    public void SetConnection(Sprite _spriteImage, string _connectionNumber, GameObject _plug)
    {
        connectionImage.sprite = _spriteImage;
        connectionNumberText.text = _connectionNumber;
        plug = _plug;
    }

    public void SetLabel(string _label)
    {
        connectionNumberText.text = _label;
    }

    // Kept for any Button OnClick wired in the prefab. Patched plugs no longer
    // have a button (it is removed on connect), so there is nothing to do here -
    // unplugging is done by clicking the plug or its channel.
    public void OnClick()
    {

    }

    // Starts the drag line from this button
    public void OnPointerDown(PointerEventData _eventData)
    {
        if (connectionsAvailablePanel == null)
            connectionsAvailablePanel = GetComponentInParent<uConnectionsAvailablePanel>();

        connectionsAvailablePanel.OnConnectionClick(plug, this.transform.position);
    }
}
