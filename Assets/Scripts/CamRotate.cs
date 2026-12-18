using UnityEngine;
using UnityEngine.InputSystem;

public class CamRotate : MonoBehaviour
{
    [SerializeField, Min(0f)] private float rotSpeed = 0.15f;

    private float mx;
    private float my;

    private void OnEnable()
    {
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
        if (mouse == null || Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }

        // 마우스가 움직인 양을 좌우와 상하 각도에 누적한다.
        Vector2 mouseDelta = mouse.delta.ReadValue();
        mx += mouseDelta.x * rotSpeed;
        my = Mathf.Clamp(my - mouseDelta.y * rotSpeed, -90f, 90f);

        transform.localRotation = Quaternion.Euler(my, mx, 0f);
    }

    private void OnDisable()
    {
        // 카메라 조작이 끝나면 커서를 다시 사용할 수 있게 한다.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
