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
    [SerializeField] private GameObject door;
    [SerializeField] private BoxCollider combatArea;
    [SerializeField] private GameState currentState = GameState.Ready;
    [SerializeField] private int killCount;

    private bool briefingComplete;

    public static GameManager Instance { get; private set; }
    public bool IsPlaying => currentState == GameState.Playing;
    public bool IsFinished => currentState == GameState.Clear || currentState == GameState.Fail;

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
        briefingComplete = false;
        if (door != null)
        {
            door.SetActive(true);
        }
    }

    private void Update()
    {
        // 설명을 들은 뒤 플레이어의 중심이 전투 구역 안에 들어와야 전투를 시작한다.
        if (currentState == GameState.Ready && briefingComplete && combatArea != null &&
            playerHealth != null && combatArea.bounds.Contains(playerHealth.transform.position))
        {
            currentState = GameState.Playing;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void CompleteMissionBriefing()
    {
        if (currentState != GameState.Ready || briefingComplete)
        {
            return;
        }

        briefingComplete = true;
        if (door != null)
        {
            door.SetActive(false);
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
