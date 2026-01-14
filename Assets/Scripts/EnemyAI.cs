using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class EnemyAI : MonoBehaviour
{
    public Transform target;
    private NavMeshAgent ai;
    void Start()
    {
        ai = GetComponent<NavMeshAgent>();
    }
    void Update()
    {
        ai.SetDestination(target.position);
    }
}
