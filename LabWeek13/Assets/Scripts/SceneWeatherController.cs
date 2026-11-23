using System;
using System.Linq;
using TMPro;
using UnityEngine;

public class SceneWeatherController : MonoBehaviour {
    [Serializable] public struct City { public string name; public float lat, lon; }

    [Header("References")]
    [SerializeField] private WeatherManager weather;
    [SerializeField] private Light sun;                       // the Directional Light
    [SerializeField] private TMP_Dropdown cityDropdown;       // optional; if empty, OnGUI buttons are used
    [SerializeField] private TMP_Text infoText;               // optional

    [Header("Skybox materials (Fantasy Skybox FREE)")]
    public Material day, night, sunny, sunless, rainy, snowy, sunrise, sunset;

    [Header("5 cities, different time zones and temperatures")]
    public City[] cities = {
        new City { name = "Orlando",   lat =  28.54f, lon =  -81.38f },
        new City { name = "Reykjavik", lat =  64.15f, lon =  -21.94f },
        new City { name = "Dubai",     lat =  25.20f, lon =   55.27f },
        new City { name = "Tokyo",     lat =  35.68f, lon =  139.69f },
        new City { name = "Sydney",    lat = -33.87f, lon =  151.21f },
    };

    // Other scripts (e.g. PlayFab analytics) can subscribe without this script knowing about them
    public event Action<string> CityChanged;

    private string lastInfo = "Loading...";

    void Start() {
        // Use the dropdown when a Canvas is available; otherwise OnGUI provides a fallback.
        if (cityDropdown != null) {
            cityDropdown.ClearOptions();
            cityDropdown.AddOptions(cities.Select(c => c.name).ToList());
            cityDropdown.onValueChanged.AddListener(Load);
        }
        Load(0);
    }

    public void Load(int i) {
        // Notify listeners before requesting data so they can track the user's selection.
        CityChanged?.Invoke(cities[i].name);
        lastInfo = $"Loading {cities[i].name}...";
        weather.GetWeather(cities[i].lat, cities[i].lon, Apply);
    }

    void Apply(WeatherResponse w) {
        // The API gives Unix timestamps, which lets the scene match the city's current light.
        string cond = w.weather[0].main;                       // Clear, Clouds, Rain, Snow...
        bool isNight    = w.dt < w.sys.sunrise || w.dt > w.sys.sunset;
        bool nearSunrise = Mathf.Abs(w.dt - w.sys.sunrise) < 2700;   // +/- 45 min
        bool nearSunset  = Mathf.Abs(w.dt - w.sys.sunset)  < 2700;

        // ----- Skybox -----
        Material sky;
        if (cond == "Rain" || cond == "Drizzle" || cond == "Thunderstorm") sky = rainy;
        else if (cond == "Snow")  sky = snowy;
        else if (nearSunrise)     sky = sunrise;
        else if (nearSunset)      sky = sunset;
        else if (isNight)         sky = night;
        else if (cond == "Clear") sky = sunny;
        else if (cond == "Clouds") sky = sunless;
        else sky = day;

        if (sky != null) RenderSettings.skybox = sky;
        else Debug.LogWarning("Skybox material not assigned in the Inspector.");

        // ----- Sun intensity / color / position -----
        float cloudFactor = 1f - (w.clouds.all / 100f) * 0.7f;   // more clouds = dimmer
        if (isNight) {
            sun.intensity = 0.1f;
            sun.color = new Color(0.5f, 0.6f, 1f);
            sun.transform.rotation = Quaternion.Euler(50f, 170f, 0f);   // "moon"
        } else {
            float t = Mathf.InverseLerp(w.sys.sunrise, w.sys.sunset, w.dt); // 0 sunrise -> 1 sunset
            sun.transform.rotation = Quaternion.Euler(Mathf.Lerp(5f, 175f, t), 170f, 0f);
            if (nearSunrise || nearSunset) {
                sun.intensity = 0.6f * cloudFactor;
                sun.color = new Color(1f, 0.55f, 0.3f);
            } else {
                sun.intensity = 1.3f * cloudFactor;
                sun.color = Color.white;
            }
        }
        DynamicGI.UpdateEnvironment();

        // ----- Local time at the city (from the API timestamp + timezone offset) -----
        DateTime local = DateTimeOffset.FromUnixTimeSeconds(w.dt + w.timezone).UtcDateTime;
        lastInfo = $"{w.name}: {w.weather[0].description}, {w.main.temp:0.#}°C, local time {local:HH:mm}";
        if (infoText != null) infoText.text = lastInfo;
    }

    // Fallback UI so the lab works even without building a Canvas
    void OnGUI() 
    {
        if (cityDropdown != null) return;

        float scale = Screen.height / 540f;               // about 2x at 1080p
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        GUI.skin.button.fontSize = 14;
        GUI.skin.button.fontStyle = FontStyle.Bold;
        GUI.skin.box.fontSize = 16;
        GUI.skin.box.fontStyle = FontStyle.Bold;
        GUI.skin.box.alignment = TextAnchor.MiddleLeft;

        GUILayout.BeginArea(new Rect(10, 10, 700, 100));
        GUILayout.BeginHorizontal();
        for (int i = 0; i < cities.Length; i++)
            if (GUILayout.Button(cities[i].name, GUILayout.Height(32))) Load(i);
        GUILayout.EndHorizontal();
        GUILayout.Box(lastInfo);                          // dark box = readable on any sky
        GUILayout.EndArea();
    }
}
