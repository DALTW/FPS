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
    [SerializeField, Min(1)] private int hp = 30;
    [SerializeField, Min(1)] private int damagePerHit = 10;
    [SerializeField, Min(0f)] private float damageDelayTime = 2f;
    [SerializeField] private Transform target;

    private float idleElapsedTime;
    private float nextAttackTime;
    private float damageEndTime;

    public EnemyState CurrentState => currentState;

    public void TakeBulletHit()
    {
        if (currentState == EnemyState.Die)
        {
            return;
        }

        hp = Mathf.Max(0, hp - damagePerHit);
        if (hp == 0)
        {
            currentState = EnemyState.Die;
            Destroy(gameObject);
            return;
        }

        // 연달아 맞으면 마지막 피격부터 대기 시간을 다시 센다.
        currentState = EnemyState.Damage;
        damageEndTime = Time.time + damageDelayTime;
    }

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
            case EnemyState.Damage:
                UpdateDamage();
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

    private void UpdateDamage()
    {
        if (Time.time >= damageEndTime)
        {
            idleElapsedTime = 0f;
            currentState = EnemyState.Idle;
        }
    }
}
