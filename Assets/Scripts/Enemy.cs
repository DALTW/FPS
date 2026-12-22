using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Enemy : MonoBehaviour
{
    private const float AttackExitMargin = 0.5f;
    private const float BombKnockbackDistance = 1f;
    private const float BombKnockbackSpeed = 8f;
    private const string AnimatorState = "State";
    private const string ReplayDamage = "ReplayDamage";
    private const string AttackAnimation = "Base Layer.Attack";
    private const string DieAnimation = "Base Layer.Die";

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
    private Animator animator;
    private float verticalSpeed;
    private float idleElapsedTime;
    private float nextAttackTime;
    private float damageEndTime;
    private Vector3 remainingKnockback;
    private bool attackMotionActive;
    private bool damagePending;

    public EnemyState CurrentState => currentState;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        if (animator != null && animator.runtimeAnimatorController == null)
        {
            animator = null;
        }
        if (animator != null)
        {
            animator.SetInteger(AnimatorState, (int)currentState);
        }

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
        TakeHit(damagePerHit, Vector3.zero);
    }

    public void TakeBombHit(int damage, Vector3 explosionPosition, Vector3 shotDirection)
    {
        Vector3 away = Vector3.ProjectOnPlane(transform.position - explosionPosition, Vector3.up);
        if (away.sqrMagnitude < 0.0001f)
        {
            // 바로 위나 아래에서 터지면 투척 방향의 수평 성분을 사용한다.
            away = Vector3.ProjectOnPlane(shotDirection, Vector3.up);
            if (away.sqrMagnitude < 0.0001f)
            {
                away = Vector3.forward;
            }
        }

        TakeHit(damage, away.normalized * BombKnockbackDistance);
    }

    private void TakeHit(int damage, Vector3 knockback)
    {
        GameManager gameManager = GameManager.Instance;
        if (damage <= 0 || currentState == EnemyState.Die || (gameManager != null && !gameManager.IsPlaying))
        {
            return;
        }

        if (knockback != Vector3.zero)
        {
            remainingKnockback = knockback;
        }

        hp = Mathf.Max(0, hp - damage);
        if (hp == 0)
        {
            attackMotionActive = false;
            damagePending = false;
            ChangeState(EnemyState.Die);
            if (animator != null && animator.isActiveAndEnabled)
            {
                animator.Play(DieAnimation, 0, 0f);
            }
            if (gameManager != null)
            {
                gameManager.RegisterKill();
            }
            return;
        }

        if (attackMotionActive)
        {
            // 체력은 즉시 줄이되 살아 있으면 공격이 끝난 뒤 피격 모션을 재생한다.
            damagePending = true;
            return;
        }

        EnterDamage();
    }

    private void EnterDamage()
    {
        // 연달아 맞으면 마지막 피격부터 대기 시간을 다시 센다.
        if (currentState == EnemyState.Damage && animator != null)
        {
            animator.SetTrigger(ReplayDamage);
        }
        ChangeState(EnemyState.Damage);
        damageEndTime = Time.time + damageDelayTime;
    }

    private void Update()
    {
        if (currentState == EnemyState.Die)
        {
            UpdateDeath();
            return;
        }

        GameManager gameManager = GameManager.Instance;
        if (gameManager != null && !gameManager.IsPlaying)
        {
            if (animator != null && gameManager.IsFinished)
            {
                animator.speed = 0f;
            }
            return;
        }

        if (remainingKnockback != Vector3.zero && !attackMotionActive)
        {
            UpdateKnockback();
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
        }

        // 추적 중이 아니어도 중력을 적용해 바닥에 닿게 한다.
        MoveWithGravity(Vector3.zero);
    }

    private void UpdateKnockback()
    {
        Vector3 next = Vector3.MoveTowards(remainingKnockback, Vector3.zero, BombKnockbackSpeed * Time.deltaTime);
        MoveWithGravity(remainingKnockback - next);
        remainingKnockback = next;
    }

    private void UpdateDeath()
    {
        if (remainingKnockback != Vector3.zero)
        {
            UpdateKnockback();
            return;
        }

        // 넉백이 끝난 몸체는 통로와 총알을 막지 않고 사망 모션만 재생한다.
        if (controller.enabled)
        {
            controller.enabled = false;
        }

        if (animator != null && animator.isActiveAndEnabled)
        {
            AnimatorStateInfo animation = animator.GetCurrentAnimatorStateInfo(0);
            if (!animation.IsName(DieAnimation) || animation.normalizedTime < 1f)
            {
                return;
            }
        }

        Destroy(gameObject);
    }

    private void ChangeState(EnemyState state)
    {
        if (currentState == state)
        {
            return;
        }

        currentState = state;
        if (animator != null)
        {
            animator.ResetTrigger(ReplayDamage);
            animator.SetInteger(AnimatorState, (int)state);
        }
    }

    private void UpdateIdle()
    {
        idleElapsedTime += Time.deltaTime;
        if (idleElapsedTime >= idleDelayTime)
        {
            idleElapsedTime = 0f;
            ChangeState(EnemyState.Move);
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
        // 벽에 막혀 옆으로 미끄러질 때도 실제 이동 방향을 바라본다.
        Vector3 displacement = transform.position - position;
        displacement.y = 0f;
        if (displacement != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(displacement, Vector3.up);
        }

        if (Vector3.Distance(transform.position, targetPosition) <= attackRange)
        {
            BeginAttack();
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
        if (attackMotionActive && animator != null && animator.isActiveAndEnabled)
        {
            AnimatorStateInfo animation = animator.GetCurrentAnimatorStateInfo(0);
            if (!animation.IsName(AttackAnimation) || animation.normalizedTime < 1f)
            {
                return;
            }
        }

        attackMotionActive = false;
        if (damagePending)
        {
            damagePending = false;
            EnterDamage();
            return;
        }

        // 추격으로 돌아가는 거리에 여유를 두어 범위 경계에서 상태가 자주 바뀌지 않게 한다.
        if (target == null || Vector3.Distance(transform.position, target.position) >= attackRange + AttackExitMargin)
        {
            ChangeState(EnemyState.Move);
            return;
        }

        if (Time.time >= nextAttackTime)
        {
            BeginAttack();
        }
    }

    private void BeginAttack()
    {
        ChangeState(EnemyState.Attack);
        if (animator != null && animator.isActiveAndEnabled)
        {
            int attackState = Animator.StringToHash(AttackAnimation);
            if (animator.HasState(0, attackState))
            {
                animator.Play(attackState, 0, 0f);
                attackMotionActive = true;
            }
        }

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
            ChangeState(EnemyState.Idle);
        }
    }
}
