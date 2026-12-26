using UnityEngine;

namespace Game.Enemies
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private GameObject _enemyPrefab;
        [SerializeField] private Transform[] _spawnPoints;

        public void SpawnWave(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Instantiate(_enemyPrefab, _spawnPoints[i % _spawnPoints.Length].position, Quaternion.identity);
            }
        }
    }
}
