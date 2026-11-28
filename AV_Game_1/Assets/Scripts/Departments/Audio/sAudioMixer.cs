using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(sCameraTrigger))]
public class sAudioMixer : sAudioGear
{
    public GameObject mixerMiniGame;

    bool isPlayingMinigame = false;

    public GameObject canvasMixer, firstSelected;

    public static bool isMixing = false;

    sCameraTrigger camTrigger;

    sPlayerUIController controller;

    public GameObject powerSupply;

    public GameObject XLR_Supply, XLR_Source;

    // How many mixing minigames this mixer has (EQ, volume) and how many are done.
    // The "Mix Band" objective completes once all of them are.
    int minigamesTotal = 0;
    int minigamesDone = 0;
    bool mixReported = false;

    public override void Start()
    {
        base.Start();

        // includes inactive children - the minigames sit in the closed canvas
        minigamesTotal = GetComponentsInChildren<sMixerMinigame>(true).Length
            + GetComponentsInChildren<sVolumeMixerMinigame>(true).Length;

        canvasMixer.SetActive(false);

        camTrigger = GetComponent<sCameraTrigger>();

        powerSupply.SetActive(false);
        XLR_Supply.SetActive(false);
        XLR_Source.SetActive(false);
    }

    // TO DO - add in a world canvas controller with single button "START MIXING"
    // START MIXING will toggle on mini game and lock player movement
    // There should be an "END" button in the mixer game

    public override void SetGear(eAudioType _typeAudio)
    {
        base.SetGear(_typeAudio);

        camTrigger.canTrigger = true;

        powerSupply.SetActive(true);
        XLR_Supply.SetActive(true);
        XLR_Source.SetActive(true);
    }

    // Called by a mixing minigame on this mixer when it is finished
    public void MinigameComplete()
    {
        minigamesDone++;

        if (mixReported || minigamesDone < minigamesTotal)
            return;

        mixReported = true;

        if (sAudioManager.audioManagerGlobal != null)
            sAudioManager.audioManagerGlobal.MixComplete();
        else
            Debug.LogWarning("Mix finished but there is no audio department in this scene");
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent<sPlayerUIController>(out sPlayerUIController _UI_Controller) && !isPlayingMinigame && isSet)
        {
            isPlayingMinigame = true;

            controller = _UI_Controller;

            if(!canvasMixer || !firstSelected)
            {
                Debug.LogWarning("canvas mixer or first selected was null for audio mixer");
                return;
            }

            controller.OpenPopup(canvasMixer, firstSelected);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && isPlayingMinigame && controller != null)
        {
            isPlayingMinigame = false;

            controller.ClosePopup();

            controller = null;
        }
    }

}
