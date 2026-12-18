using UnityEngine;

public class Enemy : MonoBehaviour
{
    private const float AttackExitMargin = 0.5f;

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
    [SerializeField, Min(0.01f)] private float attackDelayTime = 1.2f;
    [SerializeField] private Transform target;

    private float idleElapsedTime;
    private float nextAttackTime;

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
            case EnemyState.Attack:
                UpdateAttack();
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
            LogAttack();
        }
    }

    private void UpdateAttack()
    {
        // 추격으로 돌아가는 거리에 여유를 두어 범위 경계에서 상태가 자주 바뀌지 않게 한다.
        if (target == null || Vector3.Distance(transform.position, target.position) >= attackRange + AttackExitMargin)
        {
            currentState = EnemyState.Move;
            return;
        }

        if (Time.time >= nextAttackTime)
        {
            LogAttack();
        }
    }

    private void LogAttack()
    {
        Debug.Log("공격", this);
        nextAttackTime = Time.time + attackDelayTime;
    }
}
