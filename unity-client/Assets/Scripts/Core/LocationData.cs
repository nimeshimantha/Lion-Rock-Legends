using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace LionRockLegends.Core
{
    [Serializable]
    public class LocationEntry
    {
        public string name;
        public string intro;
        public int enemy_count;
        public string reward;
    }

    /// <summary>
    /// Loads and caches locations.json from StreamingAssets.
    /// Uses Newtonsoft.Json (com.unity.nuget.newtonsoft-json) because Unity's JsonUtility
    /// cannot deserialize top-level JSON dictionaries directly.
    /// </summary>
    public class LocationData
    {
        private readonly Dictionary<string, LocationEntry> _locations;

        public LocationData(Dictionary<string, LocationEntry> locations)
        {
            _locations = locations ?? new Dictionary<string, LocationEntry>();
        }

        public static LocationData ParseJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return new LocationData(new Dictionary<string, LocationEntry>());
            }

            Dictionary<string, LocationEntry> parsed =
                JsonConvert.DeserializeObject<Dictionary<string, LocationEntry>>(json);
            return new LocationData(parsed);
        }

        public LocationEntry GetLocation(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return null;
            }

            return _locations.TryGetValue(id, out LocationEntry entry) ? entry : null;
        }

        public IReadOnlyDictionary<string, LocationEntry> All => _locations;

        /// <summary>
        /// Reads StreamingAssets/locations.json using File.ReadAllText on desktop
        /// and UnityWebRequest on Android (where StreamingAssets is packed inside the APK).
        /// </summary>
        public static IEnumerator LoadFromStreamingAssets(Action<LocationData> onLoaded)
        {
            string filePath = Path.Combine(Application.streamingAssetsPath, "locations.json");

#if UNITY_ANDROID && !UNITY_EDITOR
            using (UnityWebRequest request = UnityWebRequest.Get(filePath))
            {
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogWarning($"Failed to load locations.json on Android: {request.error}");
                    onLoaded?.Invoke(new LocationData(new Dictionary<string, LocationEntry>()));
                    yield break;
                }

                onLoaded?.Invoke(ParseJson(request.downloadHandler.text));
            }
#else
            if (!File.Exists(filePath))
            {
                Debug.LogWarning($"locations.json not found at {filePath}");
                onLoaded?.Invoke(new LocationData(new Dictionary<string, LocationEntry>()));
                yield break;
            }

            string json = File.ReadAllText(filePath);
            onLoaded?.Invoke(ParseJson(json));
            yield return null;
#endif
        }
    }
}
