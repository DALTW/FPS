using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class Bullet : MonoBehaviour
{
    [SerializeField, Min(0f)] private float speed = 15f;
    [SerializeField, Min(1)] private int bombDamage = 50;
    [SerializeField] private GameObject explosionPrefab;

    private bool hasHit;

    private void Awake()
    {
        // 발사 방향으로 초기 속도를 한 번만 주고, 이후 탄도는 물리에 맡긴다.
        Rigidbody body = GetComponent<Rigidbody>();
        body.linearVelocity = transform.forward * speed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasHit)
        {
            return;
        }

        // 같은 프레임에 여러 곳에 닿아도 첫 충돌만 처리한다.
        hasHit = true;
        ContactPoint contact = collision.GetContact(0);
        Enemy enemy = collision.collider.GetComponentInParent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeBombHit(bombDamage, contact.point, transform.forward);
        }

        if (explosionPrefab != null)
        {
            Quaternion rotation = Quaternion.FromToRotation(Vector3.up, contact.normal)
                * explosionPrefab.transform.rotation;
            GameObject explosion = Instantiate(explosionPrefab, contact.point, rotation);
            Destroy(explosion, 3f);
        }

        Destroy(gameObject);
    }
}
