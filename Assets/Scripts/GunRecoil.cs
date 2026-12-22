using UnityEngine;

[DefaultExecutionOrder(50)]
public class GunRecoil : MonoBehaviour
{
    [SerializeField, Min(0f)] private float kickDistance = 0.09f;
    [SerializeField, Min(0.01f)] private float returnDuration = 0.12f;
    [SerializeField, Min(0f)] private float shakeDistance = 0.018f;
    [SerializeField, Min(0.01f)] private float shakeDuration = 0.14f;

    private Transform cameraTransform;
    private Vector3 gunRestPosition;
    private Vector3 cameraRestPosition;
    private float elapsed;
    private bool reacting;

    private void Awake()
    {
        cameraTransform = transform.parent;
        gunRestPosition = transform.localPosition;
        if (cameraTransform != null)
        {
            cameraRestPosition = cameraTransform.localPosition;
        }
    }

    public void Play()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        reacting = true;
        elapsed = 0f;
        transform.localPosition = gunRestPosition + Vector3.back * kickDistance;
    }

    private void Update()
    {
        // 다음 발사의 판정 전에 카메라를 기준 위치로 돌려놓는다.
        if (reacting && cameraTransform != null)
        {
            cameraTransform.localPosition = cameraRestPosition;
        }
    }

    private void LateUpdate()
    {
        if (!reacting)
        {
            return;
        }

        elapsed += Time.deltaTime;
        float returnProgress = Mathf.Clamp01(elapsed / returnDuration);
        float shakeProgress = Mathf.Clamp01(elapsed / shakeDuration);
        if (returnProgress >= 1f && shakeProgress >= 1f)
        {
            ResetPose();
            return;
        }

        float kick = Mathf.SmoothStep(kickDistance, 0f, returnProgress);
        transform.localPosition = gunRestPosition + Vector3.back * kick;

        // 회전값은 CamRotate가 관리하고, 흔들림은 렌더링 직전 카메라 위치에만 더한다.
        if (cameraTransform != null)
        {
            float phase = shakeProgress * Mathf.PI * 4f;
            float strength = 1f - shakeProgress;
            Vector3 offset = new Vector3(Mathf.Sin(phase), Mathf.Cos(phase), 0f) * (shakeDistance * strength * strength);
            cameraTransform.localPosition = cameraRestPosition + cameraTransform.localRotation * offset;
        }
    }

    public void ResetPose()
    {
        if (!reacting)
        {
            return;
        }

        reacting = false;
        transform.localPosition = gunRestPosition;
        if (cameraTransform != null)
        {
            cameraTransform.localPosition = cameraRestPosition;
        }
    }

    private void OnDisable()
    {
        ResetPose();
    }
}
