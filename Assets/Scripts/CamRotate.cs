using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class CamRotate : MonoBehaviour
{
    [SerializeField, Min(0f)] private float rotSpeed = 0.15f;
    [SerializeField, Range(1f, 179f)] private float zoomFov = 20f;
    [SerializeField, Range(0f, 1f)] private float zoomSensitivity = 0.3f;
    [SerializeField, Min(0.01f)] private float zoomDuration = 0.2f;

    private Camera viewCamera;
    private float originalFov;
    private float zoomProgress;
    private float mx;
    private float my;

    private void OnEnable()
    {
        viewCamera = GetComponent<Camera>();
        originalFov = viewCamera.fieldOfView;
        zoomProgress = 0f;

        // 카메라가 현재 바라보는 방향에서 회전을 시작한다.
        Vector3 angles = transform.localEulerAngles;
        mx = angles.y;
        my = Mathf.Clamp(Mathf.DeltaAngle(0f, angles.x), -90f, 90f);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        bool canRotate = mouse != null && Cursor.lockState == CursorLockMode.Locked;
        bool isZooming = canRotate && mouse.rightButton.isPressed;

        // 버튼을 중간에 떼도 현재 확대 정도에서 시작해 부드럽게 돌아온다.
        float targetProgress = isZooming ? 1f : 0f;
        if (zoomProgress != targetProgress)
        {
            zoomProgress = Mathf.MoveTowards(zoomProgress, targetProgress, Time.deltaTime / zoomDuration);
            viewCamera.fieldOfView = Mathf.SmoothStep(originalFov, Mathf.Min(zoomFov, originalFov), zoomProgress);
        }

        if (!canRotate)
        {
            return;
        }

        // 마우스가 움직인 양을 좌우와 상하 각도에 누적한다.
        Vector2 mouseDelta = mouse.delta.ReadValue();
        float sensitivity = isZooming ? rotSpeed * zoomSensitivity : rotSpeed;
        mx += mouseDelta.x * sensitivity;
        my = Mathf.Clamp(my - mouseDelta.y * sensitivity, -90f, 90f);

        transform.localRotation = Quaternion.Euler(my, mx, 0f);
    }

    private void OnDisable()
    {
        if (viewCamera != null)
        {
            viewCamera.fieldOfView = originalFov;
        }

        // 카메라 조작이 끝나면 커서를 다시 사용할 수 있게 한다.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
