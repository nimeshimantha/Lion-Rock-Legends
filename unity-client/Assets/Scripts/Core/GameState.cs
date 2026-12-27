using System;
using System.Collections.Generic;
using UnityEngine;

namespace LionRockLegends.Core
{
    public class GameState : MonoBehaviour
    {
        public const int MaxHealth = 100;

        public static GameState Instance { get; private set; }

        public string PlayerName { get; set; } = "Traveler";
        public int Health { get; private set; } = MaxHealth;
        public string CurrentLocation { get; private set; } = "sigiriya";
        public List<string> CompletedQuests { get; private set; } = new List<string>();
        public List<string> Inventory { get; private set; } = new List<string>();

        public event Action<int> HealthChanged;
        public event Action<string> LocationChanged;
        public event Action<string> QuestCompleted;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void Damage(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Health = Mathf.Clamp(Health - amount, 0, MaxHealth);
            HealthChanged?.Invoke(Health);
        }

        public void Heal(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Health = Mathf.Clamp(Health + amount, 0, MaxHealth);
            HealthChanged?.Invoke(Health);
        }

        public void SetLocation(string locationId)
        {
            if (string.IsNullOrWhiteSpace(locationId) || CurrentLocation == locationId)
            {
                return;
            }

            CurrentLocation = locationId;
            LocationChanged?.Invoke(CurrentLocation);
        }

        public void CompleteQuest(string questId)
        {
            if (string.IsNullOrWhiteSpace(questId) || CompletedQuests.Contains(questId))
            {
                return;
            }

            CompletedQuests.Add(questId);
            QuestCompleted?.Invoke(questId);
        }

        public void AddInventoryItem(string item)
        {
            if (string.IsNullOrWhiteSpace(item) || Inventory.Contains(item))
            {
                return;
            }

            Inventory.Add(item);
        }

        public PlayerProgressDto ToDto()
        {
            return new PlayerProgressDto
            {
                player_name = PlayerName,
                health = Health,
                current_location = CurrentLocation,
                completed_quests = CompletedQuests.ToArray(),
                inventory = Inventory.ToArray()
            };
        }

        public void LoadFromDto(PlayerProgressDto dto)
        {
            if (dto == null)
            {
                return;
            }

            if (!string.IsNullOrEmpty(dto.player_name))
            {
                PlayerName = dto.player_name;
            }

            Health = Mathf.Clamp(dto.health, 0, MaxHealth);
            HealthChanged?.Invoke(Health);

            if (!string.IsNullOrEmpty(dto.current_location))
            {
                CurrentLocation = dto.current_location;
                LocationChanged?.Invoke(CurrentLocation);
            }

            CompletedQuests = dto.completed_quests != null
                ? new List<string>(dto.completed_quests)
                : new List<string>();

            Inventory = dto.inventory != null
                ? new List<string>(dto.inventory)
                : new List<string>();
        }
    }
}
