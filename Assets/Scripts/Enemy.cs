using UnityEngine;

public class Enemy : MonoBehaviour
{
    public enum EnemyState
    {
        Idle,
        Move,
        Attack,
        Damage,
        Die
    }

    [SerializeField] private EnemyState currentState = EnemyState.Idle;
    [SerializeField, Min(0f)] private float idleDelayTime = 2f;
    [SerializeField, Min(0f)] private float moveSpeed = 5f;
    [SerializeField, Min(0f)] private float attackRange = 2f;
    [SerializeField] private Transform target;

    private float idleElapsedTime;

    public EnemyState CurrentState => currentState;

    private void Update()
    {
        switch (currentState)
        {
            case EnemyState.Idle:
                UpdateIdle();
                break;
            case EnemyState.Move:
                UpdateMove();
                break;
        }
    }

    private void UpdateIdle()
    {
        idleElapsedTime += Time.deltaTime;
        if (idleElapsedTime >= idleDelayTime)
        {
            idleElapsedTime = 0f;
            currentState = EnemyState.Move;
        }
    }

    private void UpdateMove()
    {
        if (target == null)
        {
            return;
        }

        Vector3 targetPosition = target.position;
        if (Vector3.Distance(transform.position, targetPosition) > attackRange)
        {
            // 플레이어가 점프해도 적은 현재 높이에서 수평으로 다가간다.
            Vector3 destination = new Vector3(targetPosition.x, transform.position.y, targetPosition.z);
            transform.position = Vector3.MoveTowards(transform.position, destination, moveSpeed * Time.deltaTime);
        }

        if (Vector3.Distance(transform.position, targetPosition) <= attackRange)
        {
            currentState = EnemyState.Attack;
        }
    }
}
