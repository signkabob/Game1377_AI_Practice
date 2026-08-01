using UnityEngine;
using UnityEngine.AI;

public class EnemyStationary : MonoBehaviour
{
    public enum EnemyAIState
    {
        Stationary,
        Chasing
    }

    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float viewAngle = 120f;

    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private EnemyAIState currentState;
    [SerializeField] private Vector3 originalPosition;


    [SerializeField] private Transform playerTransform;
    [SerializeField] private bool HasLineOfSightToPlayer;

    private void Awake()
    {
        if (agent == null)
        {
            agent = GetComponent<NavMeshAgent>();
        }

        if (playerTransform == null)
        {
            GameObject player = GameObject.Find("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        originalPosition = transform.position;
    }

    public void SetState(EnemyAIState newState)
    {
        if (currentState != newState)
        {
            currentState = newState;
        }
    }

    // Update is called once per frame
    void Update()
    {
        Detection();

        if (currentState == EnemyAIState.Stationary)
        {
            if (transform.position != originalPosition)
            {
                {
                    agent.SetDestination(originalPosition);
                }
            }

        }
        else if (currentState == EnemyAIState.Chasing)
        {
            agent.SetDestination(playerTransform.position);
        }
    }

    private void Detection()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
        bool isPlayerInRange = distanceToPlayer <= detectionRange;
        if (isPlayerInRange)
        {
            Vector3 vectorToPlayerNormalized = (playerTransform.position - transform.position).normalized;
            float angleToPlayer = Vector3.Angle(transform.forward, vectorToPlayerNormalized);
            bool isPlayerInViewAngle = angleToPlayer <= (viewAngle / 2.0f);
            Debug.DrawRay(transform.position, vectorToPlayerNormalized * distanceToPlayer);

            if (isPlayerInViewAngle && distanceToPlayer > 0.1f)
            {
                HasLineOfSightToPlayer = !Physics.Raycast(transform.position, vectorToPlayerNormalized, distanceToPlayer);
                SetState(EnemyAIState.Chasing);
            }
            else
            {
                HasLineOfSightToPlayer = false;
                SetState(EnemyAIState.Stationary);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.yellow;
        float halfAngle = viewAngle / 2f;
        Vector3 leftDirection = Quaternion.Euler(0, -halfAngle, 0) * transform.forward * detectionRange;
        Vector3 rightDirection = Quaternion.Euler(0, halfAngle, 0) * transform.forward * detectionRange;

        Gizmos.DrawLine(transform.position, transform.position + leftDirection);
        Gizmos.DrawLine(transform.position, transform.position + rightDirection);
        Gizmos.DrawLine(transform.position + leftDirection, transform.position + rightDirection);
    }
}