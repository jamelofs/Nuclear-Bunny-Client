using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class StartButton : NetworkBehaviour
{
    public GameObject deathButton;
    public GameObject startScreen;
    public GameObject deathScreen;
    // Start is called before the first frame update

    private void Start()
    {
        deathScreen.SetActive(false);
    }
    // Update is called once per frame
    public void TaskOnClick()
    {
        //Cursor.lockState = CursorLockMode.Locked;
        //Cursor.visible = false;
        Button deathButtonCode = deathButton.GetComponent<Button>();
        deathButtonCode.StartCoroutine(deathButtonCode.countdownRoutine());
        startScreen.SetActive(false);
    }


}
