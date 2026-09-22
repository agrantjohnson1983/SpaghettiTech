using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEditor.VersionControl;

public class CanvasWarehouse : MonoBehaviour
{
    public GameObject startScreen;

    bool isHiring = false;

    public GameObject hiringPanel;

    public SO_EventsUI soUI;

    public TextMeshProUGUI textMoney;

    public GameObject gigSelectScreen;
    public TMP_Text textGig;

    float money;

    public SO_AudioEventChannel soAudio;

    public TMP_Text textMessageMain;

    private void Awake()
    {
        //if (GameManager.gm.canvasGameplay.gameObject != this.gameObject)
        //    Destroy(this.gameObject);
        MessageSend("", 0f);
    }

    private void OnEnable()
    {
        soUI.crewHire.AddListener(OnCharacterHire);

        soUI.messageEvent.AddListener(MessageSend);
    }

   
    private void OnDisable()
    {
        soUI.crewHire.RemoveListener(OnCharacterHire);

        soUI.messageEvent.RemoveListener(MessageSend);
    }

    // Start is called before the first frame update
    void Start()
    {
        hiringPanel.SetActive(false);

        gigSelectScreen.SetActive(false);
    }

    private void OnCharacterHire(SO_CrewProfile _crew)
    {
        Debug.Log("You hired " + _crew.crewName);

        if (soAudio != null)
            soAudio.TriggerSFX("CrewHire");
    }

    public void OnStartButton()
    {
        startScreen.SetActive(false);
        GameManager.gm.StartGameplay();
    }

    public void ToggleGigSelectScreen(bool _isOn)
    {
        gigSelectScreen.gameObject.SetActive(_isOn);
    }

    public void SetGigText(string _text)
    {
        textGig.text = _text;
    }

    public void ToggleHireScreen()
    {
        isHiring = !isHiring;

        //hiringButton.SetActive(!isHiring);

        Debug.Log("Setting hiring panel to : " + isHiring);

        if(isHiring)
            hiringPanel.SetActive(isHiring);

        else
            hiringPanel.GetComponent<sHiringScreen>().Close();

        //GameManager.gm.ToggleOrbitCamera(isHiring);
    }

    // MESSAGES

    private void MessageSend(string _message, float _time)
    {
        Debug.Log("Message send triggered on canvas warehouse");

        // turns object on
        textMessageMain.gameObject.SetActive(true);

        // turn alpha on
        textMessageMain.CrossFadeAlpha(1, 0f, false);

        // set message
        textMessageMain.text = _message;

        // slowly fade alpha out
        textMessageMain.CrossFadeAlpha(0, _time, false);

        //textMessageMain.CrossFadeColor()

        // turns off message in time
        Invoke("TurnOffMessage", _time + 0.5f);
    }

    void TurnOffMessage()
    {
        textMessageMain.gameObject.SetActive(false);
    }
}
