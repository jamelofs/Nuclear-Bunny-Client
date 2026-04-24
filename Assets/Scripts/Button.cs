using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class Button : NetworkBehaviour
{
    public UnityEngine.UI.Button deathButton;
    public float countdown;
    public GameObject bombPrefab;
    public GameObject player;
    public Camera cam;

    // Start is called before the first frame update
    void Start()
    {
        UnityEngine.UI.Button btn = deathButton.GetComponent<UnityEngine.UI.Button>();
        btn.gameObject.SetActive(false);
        var bombPrefab = Resources.Load("Assets/AurynSky/Rockets Missiles and Bombs/Prefabs/Red/Rocket29_Red.prefab") as GameObject;
        btn.onClick.AddListener(TaskOnClick);
     }

    // Update is called once per frame
    public void TaskOnClick()
    {
        Vector3 pos = new Vector3((player.transform.position + cam.transform.forward * 20).x, 20, (player.transform.position + cam.transform.forward * 20).z);
        GameObject bomb = GameObject.Instantiate(bombPrefab, pos, Quaternion.AngleAxis(180, new Vector3(1, 0, 0)));

    }
    public IEnumerator countdownRoutine()
    {
        yield return new WaitForSeconds(countdown);
        UnityEngine.UI.Button btn = deathButton.GetComponent<UnityEngine.UI.Button>();
        btn.gameObject.SetActive(true);
    }
}
