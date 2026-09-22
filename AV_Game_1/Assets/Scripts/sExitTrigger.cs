using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sExitTrigger : MonoBehaviour
{
    public GameObject exitCanvas;

    sPlayerCharacter playerRef;

    private void Start()
    {
        exitCanvas.SetActive(false);
    }

    public void OnYesClicked()
    {
        if (playerRef != null)
            GameManager.gm.EndLevel(playerRef);
        else
            Debug.LogWarning("Player ref null and Yes was clicked to end level!");

        exitCanvas.SetActive(false);
    }

    public void OnNoClicked()
    {
        playerRef.ToggleMovement(true);

        playerRef = null;

        exitCanvas.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(playerRef == null && other.gameObject.TryGetComponent<sPlayerCharacter>(out sPlayerCharacter _player))
        {
            playerRef = _player;

            playerRef.ToggleMovement(false);

            exitCanvas.SetActive(true);
        }
    }

    

}
