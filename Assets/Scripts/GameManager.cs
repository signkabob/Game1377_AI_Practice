using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] Transform playerTransform;
    [SerializeField] Transform cameraTransform;
    [SerializeField] Vector3 respawnPosition;
    [SerializeField] Vector3 respawnCamPosition;
    [SerializeField] Quaternion respawnCamRotation;

    [SerializeField] NavMeshAgent[] enemies;
    [SerializeField] GameObject key;
    [SerializeField] GameObject door;

    private bool HasKey = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playerTransform == null)
        {
            GameObject player = GameObject.Find("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        if (cameraTransform == null)
        {
            GameObject camera = GameObject.Find("Main Camera");
            if (camera != null)
            {
                cameraTransform = camera.transform;
            }
        }
        respawnPosition = playerTransform.position;
        respawnCamPosition = cameraTransform.position;
        respawnCamRotation = cameraTransform.rotation;
    }

    public void RespawnPlayer()
    {
        playerTransform.position = respawnPosition;
        cameraTransform.position = respawnCamPosition;
        cameraTransform.rotation = respawnCamRotation;
    }

    public void ReceiveKey()
    {
        HasKey = true;
        key.SetActive(false);
    }

    public void OpenDoor()
    {
        if (HasKey)
        {
            door.SetActive(false);
            foreach (NavMeshAgent enemy in enemies)
            {
                enemy.isStopped = true;
                enemy.ResetPath();
                // Will crash the game because the script tried to use the component
                enemy.enabled = false;
            }
        }
    }
}
