using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Ready,
        Playing,
        Clear,
        Fail
    }

    [SerializeField, Min(1)] private int targetKill = 3;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private GameState currentState = GameState.Ready;
    [SerializeField] private int killCount;

    public static GameManager Instance { get; private set; }
    public bool IsPlaying => currentState == GameState.Playing;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("씬에 GameManager는 하나만 있어야 합니다.", this);
            enabled = false;
            return;
        }

        Instance = this;
        currentState = GameState.Ready;
        killCount = 0;
    }

    private void Start()
    {
        currentState = GameState.Playing;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void RegisterKill()
    {
        if (!IsPlaying)
        {
            return;
        }

        killCount++;
        Debug.Log($"처치 수: {killCount}/{targetKill}", this);
        if (killCount >= targetKill)
        {
            FinishGame(GameState.Clear);
        }
    }

    public void ReportPlayerDeath()
    {
        if (IsPlaying)
        {
            FinishGame(GameState.Fail);
        }
    }

    private void FinishGame(GameState finalState)
    {
        // 다른 컴포넌트가 이 프레임에도 종료 상태를 읽을 수 있게 먼저 상태를 바꾼다.
        currentState = finalState;
        if (playerHealth != null)
        {
            playerHealth.StopPlaying(finalState == GameState.Fail);
        }
    }
}
