using System;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

public interface ILogin {
    void Login(Action<LoginResult> onSuccess, Action<PlayFabError> onFailure);
}

public class DeviceLogin : ILogin {
    private readonly string deviceId;

    public DeviceLogin(string deviceId) {
        this.deviceId = deviceId;
    }

    public void Login(Action<LoginResult> onSuccess, Action<PlayFabError> onFailure) {
        var request = new LoginWithCustomIDRequest {
            CustomId = deviceId,
            CreateAccount = true
        };
        PlayFabClientAPI.LoginWithCustomID(request, onSuccess, onFailure);
    }
}

public class LoginManager {
    private ILogin loginMethod;

    public void SetLoginMethod(ILogin method) {
        loginMethod = method;
    }

    public void Login(Action<LoginResult> onSuccess, Action<PlayFabError> onFailure) {
        if (loginMethod != null) {
            loginMethod.Login(onSuccess, onFailure);
        } else {
            Debug.LogError("No login method set!");
        }
    }
}