using UnityEngine;

namespace MLGShoot
{
    public class EnemyHealth : MonoBehaviour
    {
        public int health = 2;

        public void TakeDamage(int amount)
        {
            health -= amount;
        }

        public bool IsDead()
        {
            return health <= 0;
        }
    }
}
