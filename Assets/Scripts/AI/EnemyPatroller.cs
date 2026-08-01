using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class EnemyPatroller : MonoBehaviour
{
    public enum EnemyAIState
    {
        Patrolling,
        Chasing
    }

    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float viewAngle = 120f;
    [SerializeField] private GameObject[] waypoints;

    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private EnemyAIState currentState;
    [SerializeField] private int waypointIndex = 0;
    [SerializeField] private float waitTime = 3f;
    [SerializeField] private float startWaitTime;
    [SerializeField] private bool isWaitingAtWaypoint;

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

        if (currentState == EnemyAIState.Patrolling)
        {
            if (agent.remainingDistance <= agent.stoppingDistance &&
            (!agent.hasPath || agent.velocity.sqrMagnitude < 0.01f))
            {
                if (!isWaitingAtWaypoint)
                {
                    startWaitTime = Time.time;
                    isWaitingAtWaypoint = true;
                }
                if (Time.time - startWaitTime > waitTime)
                {
                    SetNextWaypoint();
                    isWaitingAtWaypoint = false;
                }
            }
        }
        else if (currentState == EnemyAIState.Chasing)
        {
            agent.SetDestination(playerTransform.position);
        }
    }

    private void SetNextWaypoint()
    {
        agent.SetDestination(waypoints[waypointIndex].transform.position);
        waypointIndex = (waypointIndex + 1) % waypoints.Length;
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
                SetState(EnemyAIState.Patrolling);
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

        DrawWaypointPath();
    }

    private void DrawWaypointPath()
    {
        if (waypoints.Length < 2)
        {
            return;
        }

        Gizmos.color = Color.blue;

        for (int i = 0; i < waypoints.Length; i++)
        {
            Vector3 currentWaypoint = waypoints[i].transform.position;
            int nextIndex = (i + 1) % waypoints.Length;
            Vector3 nextWaypoint = waypoints[nextIndex].transform.position;

            Gizmos.DrawLine(currentWaypoint, nextWaypoint);

            DrawArrowHead(currentWaypoint, nextWaypoint, 0.5f);
        }
    }

    private void DrawArrowHead(Vector3 from, Vector3 to, float arrowSize)
    {
        Vector3 direction = (to - from).normalized;
        Vector3 midpoint = from + (to - from) * 0.5f;

        Vector3 right = Vector3.Cross(direction, Vector3.up).normalized * arrowSize;
        Vector3 up = Vector3.Cross(right, direction).normalized * arrowSize;

        Vector3 arrowTip = midpoint + direction * arrowSize;

        Gizmos.DrawLine(midpoint + right, arrowTip);
        Gizmos.DrawLine(midpoint - right, arrowTip);
        Gizmos.DrawLine(midpoint + up, arrowTip);
        Gizmos.DrawLine(midpoint - up, arrowTip);
    }
}
