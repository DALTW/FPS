using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHp = 100;
    [SerializeField] private Text hpText;
    [SerializeField] private GameObject gameOverText;
    [SerializeField] private GameObject crosshair;

    private int hp;

    public bool IsDead => hp == 0;

    private void Awake()
    {
        hp = maxHp;
        UpdateHpText();
        if (gameOverText != null)
        {
            gameOverText.SetActive(false);
        }
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0)
        {
            return;
        }

        hp = Mathf.Max(0, hp - amount);
        UpdateHpText();
        if (IsDead)
        {
            EndGame();
        }
    }

    private void UpdateHpText()
    {
        if (hpText != null)
        {
            hpText.text = $"HP : {hp}";
        }
    }

    private void EndGame()
    {
        // 플레이어 입력을 읽는 컴포넌트를 꺼서 이동, 시점, 사격을 멈춘다.
        if (TryGetComponent(out PlayerMove movement))
        {
            movement.enabled = false;
        }

        if (TryGetComponent(out PlayerFire fire))
        {
            fire.enabled = false;
        }

        CamRotate cameraControl = GetComponentInChildren<CamRotate>();
        if (cameraControl != null)
        {
            cameraControl.enabled = false;
        }

        if (crosshair != null)
        {
            crosshair.SetActive(false);
        }

        if (gameOverText != null)
        {
            gameOverText.SetActive(true);
        }
    }
}
