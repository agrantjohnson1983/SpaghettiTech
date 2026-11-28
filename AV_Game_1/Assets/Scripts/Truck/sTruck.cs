using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class sTruck : MonoBehaviour
{
    public static sTruck truckGlobal;

    public Vector3 camOffset;

    public Transform camMoveTransform;

    public static bool isLoaded = false;

    public static bool hatchClosed = false;

    public Animator animator;

    public GameObject canvasLoaded;

    public GameObject pTruckItemUI;

    public Transform transformItemUI;

    List<GameObject> instantiatedNeededUI = new List<GameObject>();

    bool isInTruck = false;

    //bool isUpdatingUI;

    public TextMeshProUGUI textLoaded;
    public string textLoadedMessage = "LOADED!";

    public GameObject textHatchClose;
    //List<SO_ItemData> itemNeededDataList, itemLoadedDataList;

    public Transform truckDriverTransform;

    public SO_AudioEventChannel soAudio;

    sPlayerCharacter _playerRef;

    // Loaded-text defaults, so it can go back if gear is pulled out after loading
    string defaultLoadedText;
    Color defaultLoadedColor;

    // Called by sGigManager.EndGig - the static flags would otherwise carry
    // into the next gig and lock the player out of the truck
    public static void ResetForNewGig()
    {
        isLoaded = false;
        hatchClosed = false;
    }

    private void Awake()
    {
        if(truckGlobal == null)
        {
            truckGlobal = this;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        instantiatedNeededUI = new List<GameObject>();

        if (textLoaded != null)
        {
            defaultLoadedText = textLoaded.text;
            defaultLoadedColor = textLoaded.color;
        }

        HandleTruckUI(false);

        if(GameManager.gm.GetGameMode() == eGameMode.gig)
        {
            List<GameObject> _tempItemObjectList = sGigManager.gigManagerGlobal.itemsLoadedObjectList;

            for (int i = 0; i < _tempItemObjectList.Count; i++)
            {
                _tempItemObjectList[i].transform.position = this.transform.position + Random.insideUnitSphere + Vector3.up;
            }
        }
    }

    public void Drive()
    {
        animator.SetTrigger("Drive");

        textHatchClose.gameObject.SetActive(false);

        //sPlayerCharacter.playerCharacterGlobal.ToggleModelVisibility(false);

        if (soAudio != null)
            soAudio.TriggerSFX("TruckDrive");

        sGigManager.gigManagerGlobal.TruckDrive();

        // TO DO : make all players temporarily disappear
    }

    // This is getting called by an animator event
    public void SceneChange()
    {
        GameManager.gm.StartTravel();
        Destroy(this.gameObject);
    }

    void HandleTruckUI(bool _isOn)
    {
        //isUpdatingUI = true;

        //Debug.Log("Setting Truck UI to: " + _isOn);

        canvasLoaded.SetActive(_isOn);

        if(_isOn)
        {
            // checks to see if you have all items - will get toggled to false if not
            bool hasAll = true;

            Dictionary<SO_ItemData, int> needed =
                sGigManager.gigManagerGlobal.GetNeededItemCounts();
            

            Dictionary<SO_ItemData, int> loaded =
                sGigManager.gigManagerGlobal.GetLoadedItemCounts();

            foreach (var pair in needed)
            {
                //Debug.Log("Spawning truck UI");

                GameObject obj = Instantiate(pTruckItemUI, transformItemUI);

                instantiatedNeededUI.Add(obj);

                uTruckItem ui = obj.GetComponent<uTruckItem>();

                ui.SetTruckItemUI(pair.Key);

                int loadedCount = loaded.TryGetValue(pair.Key, out int count)
                    ? count
                    : 0;

                ui.SetQuantity(count, pair.Value);

                if((count/pair.Value) < 1)
                {
                    int numberNeeded = pair.Value - count;

                    //Debug.Log("Still need to get " + numberNeeded + " " + pair.Key + "s");
                    hasAll = false;
                }
            }

            if(hasAll)
            {
                if(hatchClosed)
                {
                    if(this.gameObject.TryGetComponent<sCameraTrigger>(out sCameraTrigger _camTrigger))
                    {
                        Debug.Log("Cam trigger disabled");
                        _camTrigger.enabled = false;
                    }
                    
                    return;
                }

                Debug.Log("LET'S GO MOFO!");
                isLoaded = true;
                textLoaded.text = textLoadedMessage;
                textLoaded.color = Color.green;
                textHatchClose.SetActive(true);

                if (soAudio != null)
                    soAudio.TriggerSFX("TruckLoaded");
            }

            // something was taken back out before the hatch closed - not loaded anymore
            else if (isLoaded && !hatchClosed)
            {
                isLoaded = false;
                textLoaded.text = defaultLoadedText;
                textLoaded.color = defaultLoadedColor;
                textHatchClose.SetActive(false);
            }

            //itemLoadedDataList = new List<SO_ItemData>();

            //itemLoadedDataList = sGigManager.gigManagerGlobal.GetItemsLoadedDataList();

            //itemNeededDataList = new List<SO_ItemData>();

            //itemNeededDataList = sGigManager.gigManagerGlobal.GetItemsNeededDataList();

            //for (int i = 0; i < itemNeededDataList.Count; i++)
            //{
            //    GameObject _obj = Instantiate(pItemNeededForGigUI, transformItemNeeded);
            //    instantiatedNeededUI.Add(_obj);
            //    _obj.GetComponent<uTruckItem>().SetTruckItemUI(itemNeededDataList[i]);
            //}

            //for (int i = 0; i < itemLoadedDataList.Count; i++)
            //{
            //    GameObject _obj = Instantiate(pItemLoadedUI, transformItemLoaded);
            //    instantiatedLoadedUI.Add(_obj);
            //    _obj.GetComponent<uTruckItem>().SetTruckItemUI(itemLoadedDataList[i]);
            //}
        }

        else
        {
            ClearUI();
        }

        //isUpdatingUI = false;
    }

    
    //List<GameObject> instantiatedLoadedUI = new List<GameObject>();

    void ClearUI()
    {
        //Debug.Log("Clearing UI");

        for (int i = 0; i < instantiatedNeededUI.Count; i++)
            Destroy(instantiatedNeededUI[i]);
        instantiatedNeededUI.Clear();

        /*for (int i = 0; i < instantiatedLoadedUI.Count; i++)
            Destroy(instantiatedLoadedUI[i]);
        instantiatedLoadedUI.Clear();*/
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent<sPlayerCharacter>(out sPlayerCharacter _player) && !isInTruck && !hatchClosed)
        {
            //Debug.Log("Triggering player entering truck");
            isInTruck = true;

            //_player.ToggleForwardCamera(true, 0.5f);

            if (sGigManager.gigManagerGlobal.CheckIfHasAGig())
                HandleTruckUI(true);
            return;
        }

        // Checks boxes for SO_Items and adds them to gig list
        else if(other.TryGetComponent<sBox>(out sBox _box))
        {
            if(_box.boxedItemDataList != null)
            {
                sGigManager.gigManagerGlobal.AddItemToGig(_box.gameObject);
            }
        }

        else if(other.TryGetComponent<iLoadable>(out iLoadable _loadable))
            {
                sGigManager.gigManagerGlobal.AddItemToGig(other.gameObject);
                //sGigManager.gigManagerGlobal.AddItemToGig(other.gameObject);
            }
    }

    private void OnTriggerExit(Collider other)
    {
        
        if (other.TryGetComponent<sPlayerCharacter>(out sPlayerCharacter _player) && isInTruck && !hatchClosed)
        {
            //Debug.Log("Triggering player exiting truck");
            isInTruck = false;
            //_player.ToggleForwardCamera(false, 0.5f);
            HandleTruckUI(false);
        }
    }
}
