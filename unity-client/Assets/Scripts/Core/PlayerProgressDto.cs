using System;

namespace LionRockLegends.Core
{
    /// <summary>
    /// Serializable DTO matching the FastAPI backend /progress contract.
    /// Field names intentionally use snake_case so Unity's JsonUtility serializes
    /// and deserializes them directly without a custom converter.
    /// Do not add player_id or updated_at here; player_id is sent via the
    /// X-Player-Id header and unknown response fields are ignored by JsonUtility.
    /// </summary>
    [Serializable]
    public class PlayerProgressDto
    {
        public string player_name = "Traveler";
        public int health = 100;
        public string current_location = "sigiriya";
        public string[] completed_quests = Array.Empty<string>();
        public string[] inventory = Array.Empty<string>();

        public string PlayerName
        {
            get => player_name;
            set => player_name = value;
        }

        public int Health
        {
            get => health;
            set => health = value;
        }

        public string CurrentLocation
        {
            get => current_location;
            set => current_location = value;
        }

        public string[] CompletedQuests
        {
            get => completed_quests;
            set => completed_quests = value ?? Array.Empty<string>();
        }

        public string[] Inventory
        {
            get => inventory;
            set => inventory = value ?? Array.Empty<string>();
        }
    }
}
