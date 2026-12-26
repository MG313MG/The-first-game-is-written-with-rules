using UnityEngine;

public class AttackExecutor : MonoBehaviour
{
    [SerializeField] private float _damage = 10f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out IDamageble damagable))
        {
            damagable.TheTakeDamage(_damage);
        }
    }
}
