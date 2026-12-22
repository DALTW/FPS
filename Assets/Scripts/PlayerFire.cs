using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerFire : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform firePosition;
    [SerializeField] private GameObject stoneImpactPrefab;
    [SerializeField] private AudioClip enemyHitSound;
    [SerializeField] private GunRecoil gunRecoil;
    [SerializeField, Min(0f)] private float rayDistance = 500f;

    private CharacterController playerCollider;

    private void Awake()
    {
        playerCollider = GetComponent<CharacterController>();
        if (bulletPrefab == null || firePosition == null || stoneImpactPrefab == null)
        {
            Debug.LogError("PlayerFire에 Bullet, FirePosition, Stone_BulletImpact를 연결해야 합니다.", this);
            enabled = false;
        }
    }

    private void LateUpdate()
    {
        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            if (gunRecoil != null)
            {
                gunRecoil.Play();
            }
            FireRay();
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.gKey.wasPressedThisFrame)
        {
            FireProjectile();
        }
    }

    private void OnDisable()
    {
        if (gunRecoil != null)
        {
            gunRecoil.ResetPose();
        }
    }

    private void FireProjectile()
    {
        Bullet bullet = Instantiate(bulletPrefab, firePosition.position, firePosition.rotation);

        // 이 총알과 발사한 플레이어 사이의 충돌만 무시한다.
        Physics.IgnoreCollision(bullet.GetComponent<SphereCollider>(), playerCollider);
    }

    private void FireRay()
    {
        Ray ray = new Ray(firePosition.position, firePosition.forward);
        RaycastHit[] hits = Physics.RaycastAll(ray, rayDistance,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        RaycastHit closestHit = default;
        float closestDistance = float.PositiveInfinity;

        // 결과의 순서는 정해져 있지 않으므로 Player를 건너뛰고 가장 가까운 표면을 찾는다.
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform.IsChildOf(transform) || hit.distance >= closestDistance)
            {
                continue;
            }

            closestHit = hit;
            closestDistance = hit.distance;
        }

        if (closestHit.collider == null)
        {
            return;
        }

        Enemy enemy = closestHit.collider.GetComponentInParent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeBulletHit();
            if (enemyHitSound != null)
            {
                AudioSource.PlayClipAtPoint(enemyHitSound, closestHit.point);
            }
            return;
        }

        Quaternion rotation = Quaternion.FromToRotation(Vector3.up, closestHit.normal)
            * stoneImpactPrefab.transform.rotation;
        GameObject impact = Instantiate(stoneImpactPrefab, closestHit.point, rotation);
        Destroy(impact, 2f);
    }
}
