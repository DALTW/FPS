using UnityEngine;

[RequireComponent(typeof(CharacterController))]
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
    [SerializeField] private float gravity = -20f;
    [SerializeField, Min(0f)] private float attackRange = 2f;
    [SerializeField, Min(0.01f)] private float attackDelayTime = 1.2f;
    [SerializeField, Min(1)] private int attackDamage = 10;
    [SerializeField, Min(1)] private int hp = 30;
    [SerializeField, Min(1)] private int damagePerHit = 10;
    [SerializeField, Min(0f)] private float damageDelayTime = 2f;
    [SerializeField] private Transform target;

    private CharacterController controller;
    private float verticalSpeed;
    private float idleElapsedTime;
    private float nextAttackTime;
    private float damageEndTime;

    public EnemyState CurrentState => currentState;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (target == null)
        {
            // 프리팹에서 생성된 적은 씬의 Player 태그로 추적 대상을 찾는다.
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }
    }

    public void TakeBulletHit()
    {
        GameManager gameManager = GameManager.Instance;
        if (currentState == EnemyState.Die || (gameManager != null && !gameManager.IsPlaying))
        {
            return;
        }

        hp = Mathf.Max(0, hp - damagePerHit);
        if (hp == 0)
        {
            currentState = EnemyState.Die;
            if (gameManager != null)
            {
                gameManager.RegisterKill();
            }
            Destroy(gameObject);
            return;
        }

        // 연달아 맞으면 마지막 피격부터 대기 시간을 다시 센다.
        currentState = EnemyState.Damage;
        damageEndTime = Time.time + damageDelayTime;
    }

    private void Update()
    {
        GameManager gameManager = GameManager.Instance;
        if (gameManager != null && !gameManager.IsPlaying)
        {
            return;
        }

        switch (currentState)
        {
            case EnemyState.Idle:
                UpdateIdle();
                break;
            case EnemyState.Move:
                UpdateMove();
                return;
            case EnemyState.Attack:
                UpdateAttack();
                break;
            case EnemyState.Damage:
                UpdateDamage();
                break;
            case EnemyState.Die:
                return;
        }

        // 추적 중이 아니어도 중력을 적용해 바닥에 닿게 한다.
        MoveWithGravity(Vector3.zero);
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
            MoveWithGravity(Vector3.zero);
            return;
        }

        Vector3 targetPosition = target.position;
        Vector3 position = transform.position;
        Vector3 horizontalMotion = Vector3.zero;
        if (Vector3.Distance(position, targetPosition) > attackRange)
        {
            // 플레이어가 점프해도 수평 이동은 XZ 평면에서 계산한다.
            Vector3 destination = new Vector3(targetPosition.x, position.y, targetPosition.z);
            horizontalMotion = Vector3.MoveTowards(position, destination, moveSpeed * Time.deltaTime) - position;
        }

        MoveWithGravity(horizontalMotion);
        if (Vector3.Distance(transform.position, targetPosition) <= attackRange)
        {
            currentState = EnemyState.Attack;
            AttackTarget();
        }
    }

    private void MoveWithGravity(Vector3 horizontalMotion)
    {
        if (controller.isGrounded && verticalSpeed < 0f)
        {
            verticalSpeed = -1f;
        }

        float deltaTime = Time.deltaTime;
        verticalSpeed += gravity * deltaTime;
        Vector3 motion = horizontalMotion + Vector3.up * (verticalSpeed * deltaTime);
        controller.Move(motion);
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
            AttackTarget();
        }
    }

    private void AttackTarget()
    {
        nextAttackTime = Time.time + attackDelayTime;
        if (target.TryGetComponent(out PlayerHealth playerHealth))
        {
            if (playerHealth.IsDead)
            {
                return;
            }

            playerHealth.TakeDamage(attackDamage);
        }

        Debug.Log("공격", this);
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
