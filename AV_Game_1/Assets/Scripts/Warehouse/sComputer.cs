using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class sComputer : MonoBehaviour
{
    public static sComputer computerGlobal;

    //public GameObject gigSelectScreen;

    bool isOnSelectScreen = false;

    public TMP_Text[] textCurrentGig;

    public string noGigText = "UNEMPLOYED - GET A GIG ASSHOLE!";

    sPlayerCharacter player = null;

    private void Awake()
    {
        if (computerGlobal == null)
            computerGlobal = this;
        else
            Destroy(this.gameObject);
    }

    private void Start()
    {
        SetText(noGigText);
    }

    public void SetText(string _text)
    {
        foreach(TMP_Text t in textCurrentGig)
        {
            if(t != null)
                t.text = _text;
        }

        GameManager.gm.canvasWarehouse.SetGigText(_text);
    }

    public void OnGigSelect()
    {
        if (player != null)
            player.ToggleMovement(true);
        else
            Debug.LogWarning("Gig picked but the computer lost track of the player - movement not restored");

        player = null;
    }

    void ToggleSelectScreen(bool _isOn)
    {
        GameManager.gm.canvasWarehouse.ToggleGigSelectScreen(_isOn);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Was TryGetComponent(out player): any other collider entering (the
        // player's grab trigger, a box, a crew member) overwrote player with
        // null, so picking a gig never gave movement back.
        if(other.TryGetComponent<sPlayerCharacter>(out sPlayerCharacter _enteringPlayer) && !isOnSelectScreen)
        {
            player = _enteringPlayer;

            isOnSelectScreen = true;

            player.ToggleMovement(false);

            ToggleSelectScreen(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && isOnSelectScreen)
        {
            isOnSelectScreen = false;

            ToggleSelectScreen(false);
        }
    }
}
