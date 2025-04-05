using UnityEngine;

namespace Base {
    public abstract class EntityBase : MonoBehaviour
    {
        public float health = 100f;
        public virtual void TakeDamage(float amount)
        {
            health -= amount;
            if (health <= 0)
            {
                Die();
            }
        }

        protected virtual void Die()
        {
            Destroy(gameObject);
        }
    }
}
