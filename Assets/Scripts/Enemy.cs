using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[DefaultExecutionOrder(10)]
public class Enemy : MonoBehaviour
{
    private const float PunchReach = 0.45f;
    private const float LastPunchFrame = 65f;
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
    [SerializeField, Min(0.01f)] private float fistRadius = 0.24f;
    [SerializeField, Min(1)] private int hp = 30;
    [SerializeField, Min(1)] private int damagePerHit = 10;
    [SerializeField, Min(0f)] private float damageDelayTime = 2f;
    [SerializeField] private Transform target;

    private CharacterController controller;
    private Animator animator;
    private Transform leftFist;
    private Transform rightFist;
    private float verticalSpeed;
    private float spawnReadyTime;
    private float nextAttackTime;
    private float damageEndTime;
    private Vector3 remainingKnockback;
    private bool attackMotionActive;
    private bool damagePending;
    private bool attackHitApplied;
    private float previousAttackProgress;
    private Vector3 previousLeftHand;
    private Vector3 previousRightHand;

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
            if (animator.isHuman && animator.avatar != null && animator.avatar.isValid)
            {
                // 손목 대신 주먹 앞쪽의 손가락 관절을 타격점으로 사용한다.
                leftFist = animator.GetBoneTransform(HumanBodyBones.LeftMiddleProximal) ??
                    animator.GetBoneTransform(HumanBodyBones.LeftHand);
                rightFist = animator.GetBoneTransform(HumanBodyBones.RightMiddleProximal) ??
                    animator.GetBoneTransform(HumanBodyBones.RightHand);
            }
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

    private void Start()
    {
        // 생성 직후 대기 시간은 한 번만 정한다.
        spawnReadyTime = Time.time + idleDelayTime;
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
        if (Time.time >= spawnReadyTime)
        {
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
        float reach = GetAttackReach();
        if (Vector3.Distance(position, targetPosition) > reach)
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

        if (Vector3.Distance(transform.position, targetPosition) <= reach)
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

        if (target == null || Vector3.Distance(transform.position, target.position) > GetAttackReach())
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
        Vector3 facing = Vector3.ProjectOnPlane(target.position - transform.position, Vector3.up);
        if (facing != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(facing, Vector3.up);
        }

        if (animator != null && animator.isActiveAndEnabled)
        {
            int attackState = Animator.StringToHash(AttackAnimation);
            if (animator.HasState(0, attackState))
            {
                animator.Play(attackState, 0, 0f);
                attackMotionActive = true;
                attackHitApplied = false;
                previousAttackProgress = 0f;
                if (leftFist != null && rightFist != null)
                {
                    previousLeftHand = leftFist.position;
                    previousRightHand = rightFist.position;
                }
            }
        }

        nextAttackTime = Time.time + attackDelayTime;
        Debug.Log("공격", this);
    }

    private float GetAttackReach()
    {
        float targetRadius = target.TryGetComponent(out CharacterController body) ? body.radius : 0f;
        return Mathf.Min(attackRange, PunchReach + fistRadius + targetRadius);
    }

    private void LateUpdate()
    {
        GameManager gameManager = GameManager.Instance;
        if (!attackMotionActive || attackHitApplied || target == null || leftFist == null || rightFist == null ||
            animator == null || !animator.isActiveAndEnabled || (gameManager != null && !gameManager.IsPlaying))
        {
            return;
        }

        AnimatorStateInfo animation = animator.GetCurrentAnimatorStateInfo(0);
        if (!animation.IsName(AttackAnimation))
        {
            return;
        }

        float progress = animation.normalizedTime;
        Vector3 left = leftFist.position;
        Vector3 right = rightFist.position;
        // Quad Punch의 65프레임 중 주먹이 상대 쪽으로 뻗는 구간만 사용한다.
        bool leftPunch = IntersectsPunchWindow(progress, 13, 18) || IntersectsPunchWindow(progress, 25, 31);
        bool rightPunch = IntersectsPunchWindow(progress, 18, 22) || IntersectsPunchWindow(progress, 32, 37);

        if ((leftPunch || rightPunch) && target.TryGetComponent(out CharacterController body) &&
            target.TryGetComponent(out PlayerHealth playerHealth) && !playerHealth.IsDead &&
            ((leftPunch && FistTouchesPlayer(previousLeftHand, left, body)) ||
             (rightPunch && FistTouchesPlayer(previousRightHand, right, body))) &&
            !IsAttackObstructed(body))
        {
            // 한 번의 공격 모션에서는 실제 첫 명중에만 피해를 적용한다.
            attackHitApplied = true;
            playerHealth.TakeDamage(attackDamage);
        }

        previousAttackProgress = progress;
        previousLeftHand = left;
        previousRightHand = right;
    }

    private bool IntersectsPunchWindow(float progress, int firstFrame, int lastFrame)
    {
        return progress >= firstFrame / LastPunchFrame && previousAttackProgress <= lastFrame / LastPunchFrame;
    }

    private bool FistTouchesPlayer(Vector3 start, Vector3 end, Collider playerCollider)
    {
        Collider[] overlaps = Physics.OverlapCapsule(start, end, fistRadius,
            1 << playerCollider.gameObject.layer, QueryTriggerInteraction.Ignore);
        foreach (Collider contact in overlaps)
        {
            if (contact == playerCollider)
            {
                return true;
            }
        }

        return false;
    }

    private bool IsAttackObstructed(Collider playerCollider)
    {
        return Physics.Linecast(controller.bounds.center, playerCollider.bounds.center, out RaycastHit hit,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) && hit.collider != playerCollider;
    }

    private void UpdateDamage()
    {
        if (Time.time >= damageEndTime)
        {
            ChangeState(EnemyState.Idle);
        }
    }
}
