// Add this script AFTER importing the PlayFab SDK, otherwise it will not compile.
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

public class PlayFabAnalytics : MonoBehaviour {
    [SerializeField] private string titleId = "PASTE_TITLE_ID";   // Title ID is not a secret
    [SerializeField] private SceneWeatherController controller;

    private bool loggedIn;
    private string queuedCity;

    void OnEnable() {
        if (controller == null) {
            Debug.LogError("PlayFab analytics requires a SceneWeatherController reference.");
            return;
        }

        controller.CityChanged += LogCity;
    }

    void OnDisable() {
        if (controller != null) controller.CityChanged -= LogCity;
    }

    void Start() {
        if (string.IsNullOrWhiteSpace(titleId) || titleId == "PASTE_TITLE_ID") {
            Debug.LogError("Set the PlayFab Title ID in the Inspector before starting analytics.");
            return;
        }

        // A custom ID keeps this simple for the lab while still giving each device a player record.
        PlayFabSettings.staticSettings.TitleId = titleId;
        var request = new LoginWithCustomIDRequest {
            CustomId = SystemInfo.deviceUniqueIdentifier,
            CreateAccount = true
        };
        PlayFabClientAPI.LoginWithCustomID(request, OnLogin, err => Debug.LogError(err.GenerateErrorReport()));
    }

    void OnLogin(LoginResult result) {
        Debug.Log("PlayFab login OK: " + result.PlayFabId);
        loggedIn = true;
        // The first selection may happen before login finishes, so send it now.
        if (!string.IsNullOrEmpty(queuedCity)) {
            string city = queuedCity;
            queuedCity = null;
            LogCity(city);
        }
    }

    // Called every time the player picks a city
    public void LogCity(string city) {
        if (!loggedIn) { queuedCity = city; return; }   // first city loads before login finishes

        // 1) Custom event (shows up under Analytics / Player events)
        PlayFabClientAPI.WritePlayerEvent(new WriteClientPlayerEventRequest {
            EventName = "city_selected",
            Body = new Dictionary<string, object> { { "city", city } }
        }, r => Debug.Log("PlayFab event sent: " + city),
           e => Debug.LogError(e.GenerateErrorReport()));

        // 2) Player data (easy to see: Dashboard > Players > your player > Player Data)
        PlayFabClientAPI.UpdateUserData(new UpdateUserDataRequest {
            Data = new Dictionary<string, string> { { "LastCity", city } }
        }, r => Debug.Log("PlayFab data saved: " + city),
           e => Debug.LogError(e.GenerateErrorReport()));
    }
}
