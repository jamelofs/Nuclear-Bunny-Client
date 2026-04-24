using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;


public class ControllerS : NetworkBehaviour
{
    public CharacterController controller;
    private Vector3 playerVelocity;
    private bool groundedPlayer;
    public float playerSpeed = 2.0f;
    private float jumpHeight = 1.0f;
    private float gravityValue = -9.81f;
    public float minX = -60f;
    public float maxX = 60f;
    public float sensitivity;
    public Camera cam;
    public Animator m_animator;
    public bool isAlive;
    public GameObject deathScreen;
    public GameObject EventSystem;
    public UnityEngine.UI.Button deathButton;
    public NetworkVariable<Vector3> Position = new NetworkVariable<Vector3>();


    float rotY = 0f;
    float rotX = 0f;


    private void Start()
    {
        isAlive = true;
        controller = GetComponent<CharacterController>();
        m_animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (IsOwner && !NetworkManager.Singleton.IsServer)
        {
            if (Input.GetKey(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            if (isAlive)
            {
                rotY += Input.GetAxis("Mouse X") * sensitivity;
                rotX += Input.GetAxis("Mouse Y") * sensitivity;

                rotX = Mathf.Clamp(rotX, minX, maxX);

                transform.localEulerAngles = new Vector3(0, rotY, 0);



                groundedPlayer = controller.isGrounded;
                if (groundedPlayer && playerVelocity.y < 0)
                {
                    playerVelocity.y = 0f;
                }


                Vector3 move = new Vector3(0, 0, Input.GetAxis("Vertical"));
                move = cam.transform.TransformDirection(move);

                if (Input.GetKey(KeyCode.LeftShift))
                {
                    //controller.Move(5 * move * Time.deltaTime * playerSpeed);

                }
                else
                {
                    //controller.Move(move * Time.deltaTime * playerSpeed);
                }

                if (Input.GetKey(KeyCode.W) && Input.GetKey(KeyCode.LeftShift))
                {
                    m_animator.SetInteger("AnimIndex", 2);
                    m_animator.SetTrigger("Next");
                }
                else if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S))
                {

                    m_animator.SetInteger("AnimIndex", 1);
                    m_animator.SetTrigger("Next");

                }
                else
                {
                    m_animator.SetInteger("AnimIndex", 0);
                    m_animator.SetTrigger("Next");

                }
                // Changes the height position of the player..
                if (Input.GetButtonDown("Jump") && groundedPlayer)
                {
                    playerVelocity.y += Mathf.Sqrt(jumpHeight * -3.0f * gravityValue);
                }

                if (Input.GetKeyDown(KeyCode.X))
                {
                    UnityEngine.UI.Button dButton = deathButton.GetComponent<UnityEngine.UI.Button>();
                    if (dButton.IsActive())
                    {
                        Button buttonCode = EventSystem.GetComponent<Button>();
                        buttonCode.TaskOnClick();
                    }
                }
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    //Mistake happened here vvvv
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }

                if (Cursor.visible && Input.GetMouseButtonDown(1))
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
                playerVelocity.y += gravityValue * Time.deltaTime;
                SubmitPositionRequestServerRpc();
                //controller.Move(playerVelocity * Time.deltaTime);
            }
            else
            {
                deathScreen.SetActive(true);
                m_animator.SetInteger("AnimIndex", 4);
            }
        }
    }
    [ServerRpc]
    void SubmitPositionRequestServerRpc(ServerRpcParams rpcParams = default)
    {
        Position.Value = transform.position;
    }
    private IEnumerator WaitForAnimation(Animation animation)
    {
        do
        {
            yield return null;
        } while (animation.isPlaying);
    }
}
