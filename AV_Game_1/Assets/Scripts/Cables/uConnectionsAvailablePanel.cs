using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// This script handles all of the connections available within the connection source and creates/destroys the buttons associated with those connections
// as well as handling the line rendering systems.
// Each button knows the plug it stands for - buttons are found by plug, never by list position.
public class uConnectionsAvailablePanel : MonoBehaviour
{
    public Transform connectionsGridTransform;

    public GameObject pButtonConnectionAvailable;

    // one button per plug waiting on the source
    List<uButtonConnectionAvailable> buttonList = new List<uButtonConnectionAvailable>();

    // connection source what starts the connection of a plug
    sConnectionSource connectionSource;

    // connection plate has all of the input channels
    uConnectionPlate connectionPlate;

    // Line Renderer Stuff
    LineRenderer lr;
    Vector3 startPos;
    Vector3 endPos;
    Camera cam;
    [SerializeField] AnimationCurve animationCurve;

    Vector3 camOffset = new Vector3(0, 0, 10);

    // this bool is used by the line renderer to know if the player is clicking the mouse which renders the line
    bool isClickingConnectionAvailable = false;

    // the plug whose button the player is dragging from
    GameObject tempClickedPlug = null;

    // this spawns a "connection" line renderer when the player connects a line
    public GameObject pConnectionLineRenderer;

    // these get set for the line renderer to determine start and end positions when making a line connection
    GameObject tempStartObj, tempEndObj;

    // connection lines gets spawned to this location
    public Transform lineRenderersTransform;

    // a list of the connection lines when they gets spawned upon making a connection
    List<sConnectionLineRenderer> lineRendererConnectionList = new List<sConnectionLineRenderer>();

    private void OnEnable()
    {
        if(lr)
            lr.enabled = false;
    }

    private void Awake()
    {
        lr = GetComponent<LineRenderer>();

        // turns the line renderer off upon start
        lr.enabled = false;
    }

    // Start is called before the first frame update
    void Start()
    {
        // sets a reference to the main camera
        cam = Camera.main;
    }

    // Line Rendere Gets toggled when "isClickingConnection" is toggled
    void Update()
    {
        // The line renderer only turns on if "isClickingConnection" is toggled on
        if(isClickingConnectionAvailable)
            LineHandler();
    }

    // Sets the reference to connection source
    public void SetConnectionSource(sConnectionSource _source)
    {
        connectionSource = _source;
    }

    // Sets the reference to connection plate
    public void SetConnectionPlate(uConnectionPlate _plate)
    {
        connectionPlate = _plate;
    }

    // Makes the buttons match the plugs waiting on the source: removes buttons
    // for plugs that left, adds buttons for new ones, renumbers the rest
    public void SetConnectionsAvailable(List<GameObject> _pluggableObjects)
    {
        // drop buttons whose plug is gone or no longer waiting
        for (int i = buttonList.Count - 1; i >= 0; i--)
        {
            uButtonConnectionAvailable button = buttonList[i];

            if (button == null || button.Plug == null || !_pluggableObjects.Contains(button.Plug))
            {
                if (button != null)
                    Destroy(button.gameObject);

                buttonList.RemoveAt(i);
            }
        }

        // add a button for any plug that does not have one yet
        foreach (GameObject plug in _pluggableObjects)
        {
            if (plug == null || FindButton(plug) != null)
                continue;

            uButtonConnectionAvailable button = Instantiate(pButtonConnectionAvailable, connectionsGridTransform).GetComponent<uButtonConnectionAvailable>();

            button.SetConnection(plug.GetComponent<iPluggable>().connectionSprite, "", plug);

            buttonList.Add(button);
        }

        RenumberButtons();
    }

    void RenumberButtons()
    {
        for (int i = 0; i < buttonList.Count; i++)
            buttonList[i].SetLabel((i + 1).ToString());
    }

    uButtonConnectionAvailable FindButton(GameObject _plug)
    {
        foreach (uButtonConnectionAvailable button in buttonList)
        {
            if (button != null && button.Plug == _plug)
                return button;
        }

        return null;
    }

    // Called when a plug gets patched to a channel - its button goes away
    public void SetButtonConnected(GameObject _plug)
    {
        isClickingConnectionAvailable = false;

        tempClickedPlug = null;

        RemoveButton(_plug);
    }

    // This gets called by a Connection Available button - turns on the drag line and remembers which plug is being dragged
    public void OnConnectionClick(GameObject _plug, Vector3 _pos)
    {
        if (_plug == null)
            return;

        startPos = _pos;

        isClickingConnectionAvailable = true;

        tempClickedPlug = _plug;
    }

    // This gets called when a plug leaves the source - removes its button
    public void DisconnectPlug(GameObject _plug)
    {
        RemoveButton(_plug);

        DisconnectLine(_plug);
    }

    void RemoveButton(GameObject _plug)
    {
        uButtonConnectionAvailable button = FindButton(_plug);

        if (button != null)
        {
            buttonList.Remove(button);
            Destroy(button.gameObject);
        }

        buttonList.RemoveAll(b => b == null);

        RenumberButtons();

        if (buttonList.Count == 0)
            this.gameObject.SetActive(false);
    }

    // The plug the player is currently dragging a line from (null if none)
    public GameObject ReturnTempPlug()
    {
        return tempClickedPlug;
    }

    // This changes the color of the connection available line that gets drawn to whatever color is input
    public void ChangeLineColor(Color _color)
    {
        lr.startColor = _color;
        lr.endColor = _color;
    }

    // This method handles the line renderer when the player clicks a button for a "connection available"
    void LineHandler()
    {
        if(lr.enabled == false)
        {
            lr.enabled = true;

            lr.useWorldSpace = true;

            lr.positionCount = 2;

            lr.SetPosition(0, startPos);
        }

        if(Mouse.current.leftButton.isPressed)
        {
            Vector3 endMousePos = Mouse.current.position.ReadValue();

            endPos = Camera.main.ScreenToWorldPoint(endMousePos + camOffset);

            lr.SetPosition(1, endPos);
        }

        if(Mouse.current.leftButton.wasReleasedThisFrame)
        {
            lr.enabled = false;

            lr.positionCount = 0;

            // cleared at the end of the frame, so a channel's Update can still read the plug this frame
            StartCoroutine(ClearDragAtEndOfFrame());
        }
    }

    IEnumerator ClearDragAtEndOfFrame()
    {
        yield return new WaitForEndOfFrame();

        isClickingConnectionAvailable = false;

        tempClickedPlug = null;
    }

    // Sets the temp connection objects for the line connection
    public void SetTempConnectionObjects(GameObject _tempStartObj, GameObject _tempEndObj)
    {
        tempStartObj = _tempStartObj;

        tempEndObj = _tempEndObj;
    }

    // Use this for setting a connection line to continually appear once it's been connected
    public void SetConnectionLine(GameObject _plug)
    {
        sConnectionLineRenderer lineRendererConnection = Instantiate(pConnectionLineRenderer, lineRenderersTransform).GetComponent<sConnectionLineRenderer>();

        lineRendererConnection.SetConnectionObjects(tempStartObj, tempEndObj, _plug);

        lineRendererConnectionList.Add(lineRendererConnection);
    }

    // Removes the connection line for a plug, if it has one
    public void DisconnectLine(GameObject _plug)
    {
        for (int i = lineRendererConnectionList.Count - 1; i >= 0; i--)
        {
            sConnectionLineRenderer line = lineRendererConnectionList[i];

            if (line == null)
            {
                lineRendererConnectionList.RemoveAt(i);
            }

            else if (line.Plug == _plug)
            {
                lineRendererConnectionList.RemoveAt(i);
                Destroy(line.gameObject);
            }
        }
    }

    private void OnDisable()
    {
        ResetLineRenderer();
    }

    void ResetLineRenderer()
    {
        isClickingConnectionAvailable = false;

        tempClickedPlug = null;

        if (lr)
            lr.enabled = false;
    }

    // Returns a reference to the connection plate
    public uConnectionPlate ReturnConnectionPlate()
    {
        return connectionPlate;
    }

    // Returns if the player is clicking connection or not
    public bool ReturnIsClickingConnectionAvailable()
    {
        return isClickingConnectionAvailable;
    }
}
