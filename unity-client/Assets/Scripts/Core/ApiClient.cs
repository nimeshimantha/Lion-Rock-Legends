using System;
using System.Collections;
using System.IO;
using System.Text;
using LionRockLegends.Core;
using UnityEngine;
using UnityEngine.Networking;

namespace LionRockLegends.Network
{
    [Serializable]
    internal class ScoreRequestDto
    {
        public int score;
    }

    public class ApiClient : MonoBehaviour
    {
        private const string PlayerIdFileName = "player_id.txt";
        private const string DefaultBaseUrl = "http://127.0.0.1:8000";

        public static ApiClient Instance { get; private set; }

        [SerializeField] private ApiConfig config;

        public string PlayerId { get; private set; } = string.Empty;
        private string BaseUrl => config != null ? config.BaseUrl : DefaultBaseUrl;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            PlayerId = LoadOrCreatePlayerId();
        }

        private string LoadOrCreatePlayerId()
        {
            string filePath = Path.Combine(Application.persistentDataPath, PlayerIdFileName);

            if (File.Exists(filePath))
            {
                string existingId = File.ReadAllText(filePath).Trim();
                if (!string.IsNullOrWhiteSpace(existingId) && existingId.Length >= 8 && existingId.Length <= 64)
                {
                    return existingId;
                }
            }

            string newId = GenerateDeviceId();
            File.WriteAllText(filePath, newId);
            return newId;
        }

        // Matches the Godot client format (two 8-hex-char chunks = 16 hex chars, valid for 8..64 backend rule).
        private static string GenerateDeviceId()
        {
            uint partA = (uint)UnityEngine.Random.Range(int.MinValue, int.MaxValue);
            uint partB = (uint)UnityEngine.Random.Range(int.MinValue, int.MaxValue);
            return $"{partA:x8}{partB:x8}";
        }

        public void SaveProgress(Action<bool, string> callback = null)
        {
            if (GameState.Instance == null)
            {
                Debug.LogWarning("ApiClient.SaveProgress called before GameState was initialized.");
                callback?.Invoke(false, "GameState missing");
                return;
            }

            string json = JsonUtility.ToJson(GameState.Instance.ToDto());
            StartCoroutine(SendRequest(UnityWebRequest.kHttpVerbPOST, "/progress", json, callback));
        }

        public void LoadProgress(Action<bool, PlayerProgressDto> callback = null)
        {
            StartCoroutine(SendRequest(UnityWebRequest.kHttpVerbGET, "/progress", null, (ok, body) =>
            {
                if (!ok)
                {
                    callback?.Invoke(false, null);
                    return;
                }

                PlayerProgressDto dto = null;
                try
                {
                    dto = JsonUtility.FromJson<PlayerProgressDto>(body);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"Failed to parse /progress response: {ex.Message}");
                    callback?.Invoke(false, null);
                    return;
                }

                callback?.Invoke(dto != null, dto);
            }));
        }

        public void SubmitScore(int score, Action<bool, string> callback = null)
        {
            string json = JsonUtility.ToJson(new ScoreRequestDto { score = score });
            StartCoroutine(SendRequest(UnityWebRequest.kHttpVerbPOST, "/scores", json, callback));
        }

        private IEnumerator SendRequest(string method, string path, string jsonBody, Action<bool, string> callback)
        {
            string url = BaseUrl + path;
            using (UnityWebRequest request = new UnityWebRequest(url, method))
            {
                if (!string.IsNullOrEmpty(jsonBody))
                {
                    byte[] bodyBytes = Encoding.UTF8.GetBytes(jsonBody);
                    request.uploadHandler = new UploadHandlerRaw(bodyBytes);
                }

                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                request.SetRequestHeader("X-Player-Id", PlayerId);

                yield return request.SendWebRequest();

                bool isSuccess = request.result == UnityWebRequest.Result.Success && request.responseCode == 200;
                string responseBody = request.downloadHandler != null ? request.downloadHandler.text : string.Empty;

                if (!isSuccess)
                {
                    Debug.LogWarning(
                        $"API {method} {path} failed. Status: {request.responseCode}, Error: {request.error}, Body: {responseBody}"
                    );
                }

                callback?.Invoke(isSuccess, responseBody);
            }
        }
    }
}
