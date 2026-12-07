using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

// Step 4 of tutorial, adapted: device login + saving/loading the last city.
public class PlayFabManager : MonoBehaviour {

    public static PlayFabManager Instance { get; private set; }

    [SerializeField] private WeatherManager weatherManager;

    private const string LastCityKey = "LastCityIndex";

    private LoginManager loginManager;
    private string playFabId;
    private bool loggedIn;

    private void Awake() {
        Instance = this;
    }

    private void Start() {
        loginManager = new LoginManager();
        DeviceIDLoginButtonClicked(SystemInfo.deviceUniqueIdentifier);
    }

    public void DeviceIDLoginButtonClicked(string deviceID) {
        loginManager.SetLoginMethod(new DeviceLogin(deviceID));
        loginManager.Login(OnLoginSuccess, OnLoginFailure);
    }

    private void OnLoginSuccess(LoginResult result) {
        Debug.Log("PlayFab login successful! PlayFabId: " + result.PlayFabId);
        playFabId = result.PlayFabId;
        loggedIn = true;
        LoadPlayerData(playFabId);
    }

    private void OnLoginFailure(PlayFabError error) {
        Debug.LogError("PlayFab login failed: " + error.GenerateErrorReport());
    }

    private void LoadPlayerData(string id) {
        var request = new GetUserDataRequest { PlayFabId = id };
        PlayFabClientAPI.GetUserData(request, OnDataSuccess, OnDataFailure);
    }

    private void OnDataSuccess(GetUserDataResult result) {
        Debug.Log("Player data loaded successfully");
        if (result.Data != null && result.Data.TryGetValue(LastCityKey, out UserDataRecord record)
            && int.TryParse(record.Value, out int index)) {
            
            weatherManager.SetCity(index);
        }
    }

    private void OnDataFailure(PlayFabError error) {
        Debug.LogError("Failed to load player data: " + error.GenerateErrorReport());
    }
}