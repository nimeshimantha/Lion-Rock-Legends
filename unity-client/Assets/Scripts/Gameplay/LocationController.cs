using System.Collections;
using System.Collections.Generic;
using LionRockLegends.Core;
using LionRockLegends.Network;
using UnityEngine;

namespace LionRockLegends.Gameplay
{
    public class LocationController : MonoBehaviour
    {
        [SerializeField] private string locationId = "sigiriya";
        [SerializeField] private Enemy enemyPrefab;
        [SerializeField] private Transform[] spawnPoints;

        private readonly List<Enemy> _livingEnemies = new List<Enemy>();
        private LocationEntry _locationEntry;
        private bool _completed;

        private IEnumerator Start()
        {
            LocationData data = null;
            yield return LocationData.LoadFromStreamingAssets(loaded => data = loaded);

            _locationEntry = data?.GetLocation(locationId);
            if (_locationEntry == null)
            {
                Debug.LogWarning($"Missing location data for id: {locationId}");
                yield break;
            }

            if (GameState.Instance != null)
            {
                GameState.Instance.SetLocation(locationId);
            }

            Debug.Log($"{_locationEntry.name} - {_locationEntry.intro}");
            SpawnEnemies();
        }

        private void SpawnEnemies()
        {
            if (enemyPrefab == null)
            {
                Debug.LogWarning($"enemyPrefab is not assigned on LocationController ({locationId}).");
                return;
            }

            if (spawnPoints == null || spawnPoints.Length == 0)
            {
                Debug.LogWarning($"No spawnPoints assigned on LocationController ({locationId}).");
                return;
            }

            int spawnCount = Mathf.Min(_locationEntry.enemy_count, spawnPoints.Length);
            for (int i = 0; i < spawnCount; i++)
            {
                Transform point = spawnPoints[i];
                if (point == null)
                {
                    continue;
                }

                Enemy enemy = Instantiate(enemyPrefab, point.position, Quaternion.identity, transform);
                enemy.Defeated += OnEnemyDefeated;
                _livingEnemies.Add(enemy);
            }
        }

        private void OnEnemyDefeated(Enemy enemy)
        {
            enemy.Defeated -= OnEnemyDefeated;
            _livingEnemies.Remove(enemy);

            if (!_completed && _livingEnemies.Count == 0)
            {
                CompleteLocation();
            }
        }

        private void CompleteLocation()
        {
            _completed = true;
            string questId = $"{locationId}_clear";
            string reward = _locationEntry != null ? _locationEntry.reward : string.Empty;

            if (GameState.Instance != null)
            {
                GameState.Instance.CompleteQuest(questId);
                GameState.Instance.AddInventoryItem(reward);
            }

            Debug.Log($"Victory! Reward: {reward}");

            if (ApiClient.Instance != null)
            {
                ApiClient.Instance.SaveProgress((ok, _) =>
                {
                    Debug.Log($"Saved: {ok}");
                });
            }
        }
    }
}
