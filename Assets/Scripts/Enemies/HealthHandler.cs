using UnityEngine;

public class HealthHandler : MonoBehaviour, IDamageble
{
    [Header("Health")]
    [SerializeField]
    private float _currentHealth;
    public float MaxHealth;

    private AISetState _aiSetState;
    void Start()
    {
        _currentHealth = MaxHealth;
        _aiSetState = GetComponent<AISetState>();
    }

    public void TheTakeDamage(float damage)
    {
        _currentHealth -= damage;
        if (_currentHealth <= 0)
        {
            TheDead();
            return;
        }
        _aiSetState.CurrentState = EnemyStates.Hit;
    }

    public void TheDead()
    {
        _aiSetState.CurrentState = EnemyStates.Die;
    }

}
