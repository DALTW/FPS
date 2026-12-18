using UnityEngine;

public class Enemy : MonoBehaviour
{
    public enum EnemyState
    {
        Idle,
        Move,
        Attack,
        Damage,
        Die
    }

    [SerializeField] private EnemyState currentState = EnemyState.Idle;

    public EnemyState CurrentState => currentState;
}
