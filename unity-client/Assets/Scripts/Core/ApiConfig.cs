using UnityEngine;

namespace LionRockLegends.Network
{
    [CreateAssetMenu(fileName = "ApiConfig", menuName = "Lion Rock Legends/API Config")]
    public class ApiConfig : ScriptableObject
    {
        // Local FastAPI URL for desktop Editor testing.
        // IMPORTANT: On Android/iOS phones, replace this with a hosted HTTPS backend URL
        // (127.0.0.1 points to the phone itself, and cleartext HTTP is blocked by default).
        [SerializeField] private string baseUrl = "http://127.0.0.1:8000";

        public string BaseUrl => baseUrl.TrimEnd('/');
    }
}
