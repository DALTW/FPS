using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMove : MonoBehaviour
{
    [SerializeField, Min(0f)] private float moveSpeed = 5f;
    [SerializeField] private float gravity = -20f;
    [SerializeField, Min(0f)] private float jumpPower = 10f;
    [SerializeField] private Transform cameraTransform;

    private CharacterController controller;
    private InputAction moveAction;
    private InputAction jumpAction;
    private float verticalSpeed;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        InputActionAsset actions = InputSystem.actions;
        moveAction = actions?.FindAction("Player/Move");
        jumpAction = actions?.FindAction("Player/Jump");

        if (moveAction == null || jumpAction == null || cameraTransform == null)
        {
            Debug.LogError("PlayerMove에 Player/Move 입력, Player/Jump 입력, 카메라가 필요합니다.", this);
            enabled = false;
        }
    }

    private void LateUpdate()
    {
        Vector2 input = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
        // 위나 아래를 끝까지 봐도 카메라의 오른쪽 방향으로 수평 앞쪽을 구할 수 있다.
        Vector3 right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
        Vector3 forward = Vector3.Cross(right, Vector3.up);
        Vector3 horizontalVelocity = (right * input.x + forward * input.y) * moveSpeed;

        // 바닥에 닿아 있을 때만 새 점프를 시작하고, 평소에는 바닥 쪽으로 살짝 누른다.
        if (controller.isGrounded && verticalSpeed <= 0f)
        {
            verticalSpeed = jumpAction.WasPressedThisFrame() ? jumpPower : -1f;
        }

        float deltaTime = Time.deltaTime;
        verticalSpeed += gravity * deltaTime;

        // 수평 이동과 중력·점프를 합쳐 한 번에 이동한다.
        Vector3 velocity = horizontalVelocity + Vector3.up * verticalSpeed;
        CollisionFlags collisions = controller.Move(velocity * deltaTime);
        if ((collisions & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
        {
            verticalSpeed = 0f;
        }
    }
}
