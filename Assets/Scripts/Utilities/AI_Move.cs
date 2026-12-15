using UnityEngine;
using UnityEngine.AI;

public class AI_Move : MonoBehaviour
{
    [Header("移动设置")]
    [Tooltip("移动速度")]
    public float moveSpeed = 3.5f;
    
    [Tooltip("巡逻点列表")]
    public Transform[] patrolPoints;
    
    [Tooltip("随机游荡范围")]
    public float wanderRange = 10f;
    
    [Tooltip("到达目标点的距离")]
    public float reachDistance = 1f;
    
    private NavMeshAgent agent;
    private int currentPointIndex = 0;
    
    void Start()
    {
        // 获取NavMeshAgent组件
        agent = GetComponent<NavMeshAgent>();
        
        if (agent == null)
        {
            Debug.LogError("AI_Move需要NavMeshAgent组件！");
            enabled = false;
            return;
        }
        
        // 设置移动速度
        agent.speed = moveSpeed;
        
        // 开始移动
        if (patrolPoints.Length > 0)
        {
            // 如果有巡逻点，前往第一个巡逻点
            agent.SetDestination(patrolPoints[0].position);
        }
        else
        {
            // 如果没有巡逻点，随机游荡
            SetRandomDestination();
        }
    }
    
    void Update()
    {
        // 检查是否到达目标点
        if (!agent.pathPending && agent.remainingDistance <= reachDistance)
        {
            if (patrolPoints.Length > 0)
            {
                // 前往下一个巡逻点
                MoveToNextPatrolPoint();
            }
            else
            {
                // 设置新的随机目标点
                SetRandomDestination();
            }
        }
    }
    
    // 移动到下一个巡逻点
    void MoveToNextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;
        
        currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
        agent.SetDestination(patrolPoints[currentPointIndex].position);
    }
    
    // 设置随机目的地
    void SetRandomDestination()
    {
        Vector3 randomDirection = Random.insideUnitSphere * wanderRange;
        randomDirection += transform.position;
        
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, wanderRange, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
}
