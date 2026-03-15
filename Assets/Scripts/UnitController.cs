using UnityEngine;
using UnityEngine.AI;

public enum UnitRole
{
    Worker,
    Guard
}

public class UnitController : MonoBehaviour
{
    public UnitRole role;
    public UnitTaskType currentTask = UnitTaskType.None;
    public NavMeshAgent agent;

    [Header("Patrol")]
    public Transform[] patrolPoints;
    private int patrolIndex = 0;

    [Header("Task State")]
    public Transform currentTarget;
    public bool isSelected;

    private void Awake()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        HandleTask();
    }

    void HandleTask()
    {
        switch (currentTask)
        {
            case UnitTaskType.Patrol:
                HandlePatrol();
                break;

            case UnitTaskType.Mine:
            case UnitTaskType.GatherWood:
            case UnitTaskType.Guard:
            case UnitTaskType.Sleep:
                HandleStayAtTarget();
                break;
        }
    }

    void HandlePatrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
            agent.SetDestination(patrolPoints[patrolIndex].position);
        }
    }

    void HandleStayAtTarget()
    {
        if (currentTarget == null) return;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            return;

        agent.SetDestination(currentTarget.position);
    }

    public void AssignPatrol(Transform[] points)
    {
        patrolPoints = points;
        patrolIndex = 0;
        currentTarget = null;
        currentTask = UnitTaskType.Patrol;

        if (patrolPoints != null && patrolPoints.Length > 0)
            agent.SetDestination(patrolPoints[0].position);
    }

    public void AssignSingleTargetTask(UnitTaskType taskType, Transform target)
    {
        currentTask = taskType;
        currentTarget = target;
        patrolPoints = null;
        agent.SetDestination(target.position);
    }
}