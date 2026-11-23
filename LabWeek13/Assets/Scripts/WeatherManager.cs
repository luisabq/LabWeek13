using System;
using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

// ---------- JSON data classes (field names must match the API's JSON) ----------
[Serializable] public class WeatherInfo { public string main; public string description; }
[Serializable] public class MainInfo    { public float temp; }
[Serializable] public class CloudInfo   { public int all; }
[Serializable] public class SysInfo     { public long sunrise; public long sunset; }
[Serializable] public class WeatherResponse {
    public WeatherInfo[] weather;
    public MainInfo main;
    public CloudInfo clouds;
    public SysInfo sys;
    public long dt;        // time of data calculation, unix UTC
    public int timezone;   // shift from UTC in seconds
    public string name;
}

public class WeatherManager : MonoBehaviour {
    [Tooltip("Optional. Better: put the key in apikey.txt in the project root (next to Assets) and gitignore it.")]
    [SerializeField] private string apiKey = "";

    private const string urlFormat =
        "https://api.openweathermap.org/data/2.5/weather?lat={0}&lon={1}&units=metric&appid={2}";

    private string Key {
        get {
            // Keep the key outside the scene when possible, so it is not stored in the asset.
            string path = Path.Combine(Application.dataPath, "..", "apikey.txt");
            if (File.Exists(path)) return File.ReadAllText(path).Trim();
            return apiKey;
        }
    }

    // Generic coroutine from the assignment: callback receives the raw response text
    private IEnumerator CallAPI(string url, Action<string> callback) {
        using (UnityWebRequest request = UnityWebRequest.Get(url)) {
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.ConnectionError) {
                Debug.LogError($"network problem: {request.error}");
            } else if (request.result == UnityWebRequest.Result.ProtocolError) {
                Debug.LogError($"response error: {request.responseCode} (401 = key not active yet or wrong)");
            } else {
                callback(request.downloadHandler.text);
            }
        }
    }

    // Public entry point: get weather for coordinates, parsed into WeatherResponse
    public void GetWeather(float lat, float lon, Action<WeatherResponse> onLoaded) {
        // Format coordinates with invariant culture so decimals always use a dot in the URL.
        string url = string.Format(CultureInfo.InvariantCulture, urlFormat, lat, lon, Key);
        StartCoroutine(CallAPI(url, json => {
            Debug.Log(json); // "Check what data you receive"
            onLoaded(JsonUtility.FromJson<WeatherResponse>(json));
        }));
    }
}
