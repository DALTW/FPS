using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class Bullet : MonoBehaviour
{
    [SerializeField, Min(0f)] private float speed = 15f;

    private void Awake()
    {
        // 발사 방향으로 초기 속도를 한 번만 주고, 이후 탄도는 물리에 맡긴다.
        Rigidbody body = GetComponent<Rigidbody>();
        body.linearVelocity = transform.forward * speed;
    }
}
