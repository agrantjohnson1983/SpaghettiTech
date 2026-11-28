using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class sBox : sInteractive, iClickable, IPointerEnterHandler, IPointerExitHandler, iLoadable, iOpenable
{
    GameManager gm;

    public GameObject inventoryPanel;

    public Vector3 inventoryPanelOffset;

    // Per-box inventory panel (was static, which made every box share the last-loaded panel)
    sInventory inventory = null;

    private int numberOfSlots;

    public List<SO_ItemData> boxedItemDataList;

    //GameObject tempInventoryObj;

    public Material materialBoxClosed;
    public Material materialBoxOpen;
    public Material materialBoxEmpty;

    bool isOpen = false;

    bool isEmpty = false;

    //int pickOffset = 0;

    //public GameObject ui_Ring;
    public float UI_ToggleDistance = 5f;
    bool isWithinOpenRange = false;

    public GameObject ui_Img;

    public Vector3 ui_Img_Offset, ui_Text_Offset;

    public GameObject pModel;

    public Texture2D boxSelectMouseImage;

    // Data asset this box was spawned/initialized from (null if placed manually in-scene)
    public SO_BoxData boxData;

    // TO DO - Box needs to generate it's own SO Data

    public SO_ItemData ItemData { get { return _itemData; } set { _itemData = value; } }

    SO_ItemData _itemData;

    public float boxTextFontSize = 0.05f;

    //bool isBeingThrown = false;

    //sPlayerCharacter playerRef = null;

    // Start is called before the first frame update
    private void Awake()
    {
        gm = GameManager.gm;

        ui_Select.SetActive(false);

        ui_Img.SetActive(false);

        inventory = inventoryPanel.GetComponent<sInventory>();

        inventory.SetBox(this);

        inventory.SetInventory(boxedItemDataList.ToArray());

        numberOfSlots = boxedItemDataList.Count;
        //ui_Text.GetComponent<TextMeshProUGUI>().fontSize = boxTextFontSize;

        //ui_Text.SetActive(false);


    }

    // Called by sBoxSpawner right after Instantiate. Applies all data-driven
    // fields (materials, slots, offsets, scale) from the given SO_BoxData.
    public void Initialize(SO_BoxData data)
    {
        if (data == null)
        {
            Debug.LogWarning($"sBox.Initialize called with null data on {gameObject.name}");
            return;
        }

        boxData = data;

        numberOfSlots = data.numberOfSlots;

        boxedItemDataList = new List<SO_ItemData>(data.startingItemData);

        // Awake already built the inventory UI from the prefab's list - rebuild it from the data
        if (inventory != null)
        {
            inventory.ResetInventory();
            inventory.SetInventory(boxedItemDataList.ToArray());
        }

        ScriptableObject _itemData = ScriptableObject.CreateInstance(typeof(SO_ItemData));

        ItemData = ((SO_ItemData)_itemData);

        ItemData.prefabItem = this.gameObject;

        ItemData.itemName = "Box";

        //ItemData.prefabItem = this.gameObject;

        //materialBoxClosed = data.materialBoxClosed;
        //materialBoxOpen = data.materialBoxOpen;
        //materialBoxEmpty = data.materialBoxEmpty;
        //boxSelectMouseImage = data.boxSelectMouseImage;

        //UI_ToggleDistance = data.UI_ToggleDistance;
        //ui_Img_Offset = data.ui_Img_Offset;
        //ui_Text_Offset = data.ui_Text_Offset;
        //inventoryPanelOffset = data.inventoryPanelOffset;

        //ApplyScale(data);

        // Make sure the model starts on the closed material to match the fresh state
        //if (pModel != null && materialBoxClosed != null)
        //    pModel.GetComponent<MeshRenderer>().material = materialBoxClosed;
    }

    void ApplyScale(SO_BoxData data)
    {
        if (pModel != null)
            pModel.transform.localScale = data.modelScale;

        float ringScale = data.autoScaleRingUI
            ? Mathf.Max(data.modelScale.x, data.modelScale.z)
            : data.ringUIScaleOverride;

        if (ui_Select != null)
            ui_Select.transform.localScale = Vector3.one * ringScale;
    }

    private void Update()
    {
        if (!isEmpty || !isOpen)
            DetectPlayer();

        //if(ui_Ring)
        //{
        //Debug.Log("Offsetting Ring UI");

        ui_Img.gameObject.transform.position = this.gameObject.transform.position + ui_Img_Offset;
        //ui_Text.gameObject.transform.position = this.gameObject.transform.position + ui_Text_Offset;
        //}

        /*if(Input.GetKey(KeyCode.F) && !isOpen && isWithinOpenRange)
        {
            Debug.Log("Open box input triggered");

            TriggerOpenBox();
        }*/
    }

    // iOpenable - CanBeOpened lets the grab controller check gating before
    // even calling TryOpen, and TryOpen double-checks it again itself so
    // this is safe to call directly too.
    public bool CanBeOpened
    {
        get { return !isOpen && isWithinOpenRange; }
    }

    // Called by whichever player's grab controller currently has this box
    // selected - _player is that specific player, not whichever player
    // DetectPlayer's proximity sweep happened to land on last. This is what
    // makes box-opening correct with more than one player in the scene:
    // each player's own grab controller only ever calls this for the box
    // IT has selected, so two players near two different boxes each open
    // their own independently, and a player near an already-open box (or
    // out of range) is blocked by CanBeOpened same as before.
    public void TryOpen(sPlayerCharacter _player)
    {
        if (!CanBeOpened)
            return;

        Debug.Log("Open box input triggered");

        playerRef = _player;

        TriggerOpenBox();
    }

    // Recalculates the panel offset's z-sign each time the box opens, based on
    // where the player currently is relative to the box, so the panel always
    // opens on the far side from the player (top-down: greater player z -> negative
    // offset, lesser player z -> positive offset). x/y magnitudes come from the data asset.
    /*Vector3 GetInventoryPanelOffset()
    {
        Vector3 offset = inventoryPanelOffset;

        bool dynamicEnabled = boxData == null || boxData.useDynamicZOffset;

        if (dynamicEnabled)
        {
            var playerObj = sPlayerCharacter.playerCharacterGlobal;

            if (playerObj != null)
            {
                float zMagnitude = Mathf.Abs(offset.z);
                offset.z = (playerObj.transform.position.z > this.transform.position.z) ? -zMagnitude : zMagnitude;
            }
        }

        return offset;
    }*/

    public void TriggerOpenBox()
    {
        //base.TriggerAction(_actionObj, _toolToUse);
        //Debug.Log("Box Open Triggered");

        // Gate on items actually left in the box (numberOfSlots is capacity and never goes down)
        if (boxedItemDataList.Count > 0)
        {
            isOpen = true;

            //Debug.Log("Opening Box");

            // gets panel offset
            //Vector3 panelOffset = GetInventoryPanelOffset();

            //turns off player movemement
            //sPlayerCharacter.playerCharacterGlobal.ToggleMovement(false);

            // turns on inventory panel
            inventoryPanel.gameObject.SetActive(true);

            // freezes box movement
            rb.constraints = RigidbodyConstraints.FreezeAll;

            // turns of ui image
            ui_Img.SetActive(false);

            // turns off UI
            ui_Select.SetActive(false);

            // triggers sfx
            if (soAudio != null)
                soAudio.TriggerSFX("BoxOpen");

            // add Vfx?
            if (soVFX != null)
                soVFX.Raise("", this.transform.position + Vector3.up * 2f, Quaternion.identity);

            if (playerRef != null)
            {
                playerRef.ToggleMovement(false);
            }

            else
            {
                Debug.LogWarning("Box open triggered with no player ref...");
                return;
            }

            if(playerRef.gameObject.TryGetComponent<sPlayerUIController>(out sPlayerUIController _controller))
            {
                inventory.SetController(_controller);
            }
        }

        else
        {
            //EmptyBox();
            Debug.Log("Slots number is less than or equal to 0");
        }
    }

    public void CloseBox()
    {
        //Debug.Log("Closing Box");

        isOpen = false;

        rb.constraints = startingConstraints;

        inventoryPanel.SetActive(false);

        //sPlayerCharacter.playerCharacterGlobal.ToggleMovement(true);

        if (playerRef != null)
            playerRef.ToggleMovement(true);

        if (soAudio != null)
            soAudio.TriggerSFX("BoxClose");

        ui_Img.SetActive(true);

        // Last item was taken - mark the box empty (after the UI reset above)
        if (boxedItemDataList.Count == 0 && !isEmpty)
            EmptyBox();
    }

    public void RemoveItemData(SO_ItemData _ItemData)
    {
        //Debug.Log("Removing Item at index: " + _index);
        boxedItemDataList.Remove(_ItemData);
    }

    public int ReturnNumberOfInventorySlots()
    {
        return numberOfSlots;
    }

    public void EmptyBox()
    {
        isEmpty = true;

        if (pModel != null && materialBoxEmpty != null && pModel.TryGetComponent<MeshRenderer>(out MeshRenderer _renderer))
            _renderer.material = materialBoxEmpty;

        ui_Img.SetActive(false);
    }

    // This gets called when a player clicks the box
    public void OnClick()
    {
        Debug.Log(gameObject.name + " OnClick called. isWithinOpenRange=" + isWithinOpenRange + " isEmpty=" + isEmpty + " isOpen=" + isOpen);


        if (isWithinOpenRange && !isEmpty && !isOpen && !IsGrabbed)
        {

            //Debug.Log(gameObject.name + " OnClick called. isWithinOpenRange=" + isWithinOpenRange + " isEmpty=" + isEmpty + " isOpen=" + isOpen);

            //if (!isOpen)
            //{

            // inventory is per-box now, so there is no other box's panel to close first
            isOpen = true;

            TriggerOpenBox();
        }
    }

    // this checks distance between the box and player and toggles on/off UI ring
    void DetectPlayer()
    {
        Collider[] colliders;

        colliders = Physics.OverlapSphere(this.transform.position, UI_ToggleDistance);

        if (colliders != null)
        {
            foreach (Collider c in colliders)
            {
                // Break as soon as a match is found - TryGetComponent's out
                // parameter is assigned on every call, success or not, so
                // without this break a later non-matching collider in the
                // same sweep silently resets playerRef back to null even
                // after a valid player was already found earlier in the
                // list.
                if (c.gameObject.TryGetComponent<sPlayerCharacter>(out sPlayerCharacter foundPlayer))
                {
                    playerRef = foundPlayer;
                    break;
                }
            }
        }

        if (playerRef == null)
        {
            //Debug.Log("Player was null in box detection");
            return;
        }

        // Checks if the player is less than the distance of the UI toggle distance and if so turns on the UI
        if (Vector3.Distance(this.transform.position, playerRef.transform.position) < UI_ToggleDistance)
        {
            isWithinOpenRange = true;
        }

        else
        {
            //Debug.Log("Outside of range of " + this.gameObject.name);

            isWithinOpenRange = false;

            if (isOpen)
                CloseBox();
        }
    }

    public override void OnGrab(sPlayerCharacter _player)
    {
        base.OnGrab(_player);

        //Debug.Log("Box On Grab Triggered");

        ui_Select.SetActive(false);

        ui_Img.SetActive(false);
    }


    public override void OffGrab(sPlayerCharacter _player)
    {
        base.OffGrab(_player);

        //Debug.Log("Box Off Grab Triggered");
    }

    public override void OnSelect(sPlayerCharacter _player)
    {
        if (_player.ReturnGrabController().isGrabbing || !canBeSelected)
            return;

        //Debug.Log("On Select on Box");

        if (!isOpen)
            ui_Select.SetActive(true);

        if (soUI != null)
        {
            soUI.TriggerControlsPopup("SPACE", "Grab");
            soUI.TriggerControlsPopup("F", "Open");
        }
    }

    public override void OffSelect()
    {
        //Debug.Log("Off Select on Box");

        ui_Select.SetActive(false);

        soUI.TriggerControlsPopup("", "Open");
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //Debug.Log("Mouse entered the box object of " + this.gameObject.name);
        if (playerRef != null)
            if (isWithinOpenRange && !playerRef.ReturnGrabController().isGrabbing)
                ui_Img.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //Debug.Log("Mouse has exited box " + this.gameObject.name);

        if (eventData.fullyExited)
            ui_Img.SetActive(false);
    }

    public sPlayerCharacter ReturnPlayerReference()
    {
        return playerRef;
    }
}