using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMove : MonoBehaviour
{
    [SerializeField, Min(0f)] private float moveSpeed = 5f;
    [SerializeField] private Transform cameraTransform;

    private CharacterController controller;
    private InputAction moveAction;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        moveAction = InputSystem.actions?.FindAction("Player/Move");

        if (moveAction == null || cameraTransform == null)
        {
            Debug.LogError("PlayerMove에 Player/Move 입력과 카메라가 필요합니다.", this);
            enabled = false;
        }
    }

    private void LateUpdate()
    {
        Vector2 input = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
        if (input == Vector2.zero)
        {
            return;
        }

        // 위나 아래를 끝까지 봐도 카메라의 오른쪽 방향으로 수평 앞쪽을 구할 수 있다.
        Vector3 right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
        Vector3 forward = Vector3.Cross(right, Vector3.up);
        Vector3 direction = right * input.x + forward * input.y;
        controller.Move(direction * (moveSpeed * Time.deltaTime));
    }
}
