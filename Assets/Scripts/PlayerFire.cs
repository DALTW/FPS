using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerFire : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform firePosition;

    private CharacterController playerCollider;

    private void Awake()
    {
        playerCollider = GetComponent<CharacterController>();
        if (bulletPrefab == null || firePosition == null)
        {
            Debug.LogError("PlayerFire에 Bullet 프리팹과 FirePosition을 연결해야 합니다.", this);
            enabled = false;
        }
    }

    private void LateUpdate()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
        {
            return;
        }

        Bullet bullet = Instantiate(bulletPrefab, firePosition.position, firePosition.rotation);

        // 이 총알과 발사한 플레이어 사이의 충돌만 무시한다.
        Physics.IgnoreCollision(bullet.GetComponent<SphereCollider>(), playerCollider);
    }
}
