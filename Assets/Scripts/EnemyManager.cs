using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField, Min(0.01f)] private float MIN_TIME = 1f;
    [SerializeField, Min(0.01f)] private float MAX_TIME = 4f;

    private float nextSpawnTime;
    private bool spawnScheduled;

    private void OnEnable()
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("EnemyManager에 Enemy 프리팹을 연결해야 합니다.", this);
            enabled = false;
            return;
        }

        spawnScheduled = false;
    }

    private void Update()
    {
        GameManager gameManager = GameManager.Instance;
        if (gameManager != null && !gameManager.IsPlaying)
        {
            spawnScheduled = false;
            return;
        }

        if (!spawnScheduled)
        {
            ScheduleNextSpawn();
            spawnScheduled = true;
            return;
        }

        if (Time.time < nextSpawnTime)
        {
            return;
        }

        Instantiate(enemyPrefab, transform.position, transform.rotation);
        ScheduleNextSpawn();
    }

    private void ScheduleNextSpawn()
    {
        // 첫 생성과 이후 생성의 대기 시간을 각각 새로 뽑는다.
        float minimum = Mathf.Max(MIN_TIME, 0.01f);
        float maximum = Mathf.Max(MAX_TIME, minimum);
        nextSpawnTime = Time.time + Random.Range(minimum, maximum);
    }
}
