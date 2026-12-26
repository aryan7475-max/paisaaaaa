using UnityEngine;

namespace Game.Enemies
{
    [CreateAssetMenu(fileName = "NewEnemyData", menuName = "Enemies/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        [Header("Stats")]
        public float MaxHealth = 100f;
        public float MovementSpeed = 3.5f;
        public float AttackDamage = 10f;
        public float AttackRange = 2f;

        [Header("Detection")]
        public float VisionRange = 20f;
        public float VisionAngle = 90f;
        public float HearingRange = 15f;
    }
}
