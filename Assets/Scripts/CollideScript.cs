using UnityEngine;
using Unity.Netcode;

public class CollideScript : NetworkBehaviour
{
    public GameObject explosion1Prefab;
    public GameObject smoke1Prefab;
//    public GameObject player;

    //Detect collisions between the GameObjects with Colliders attached
    private void Start()
    {
        var explosion1Prefab = Resources.Load("Assets/JMO Assets/WarFX/_Effects/Explosions/WFXMR_Nuke.prefab") as GameObject;
        var smoke1Prefab = Resources.Load("Assets/JMO Assets/WarFX/_Effects/Smoke/WFX_SmokeGrenade Gray.prefab") as GameObject;

    }
    void OnCollisionEnter(Collision collision)
    {
        Vector3 pos = new Vector3(transform.position.x, transform.position.y-5, transform.position.z);
        GameObject explode1 = GameObject.Instantiate(explosion1Prefab, pos, Quaternion.AngleAxis(90, new Vector3(0, 0, 0)));

        GameObject smoke1 = GameObject.Instantiate(smoke1Prefab, pos, Quaternion.AngleAxis(90, new Vector3(0, 0, 0)));

        Destroy(gameObject);
    }
}