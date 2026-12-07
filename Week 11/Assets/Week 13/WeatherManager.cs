using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

[Serializable] public class WeatherInfo {public string main; public string description;}
[Serializable] public class MainInfo {public float temp;}
[Serializable] public class CloudInfo {public int all;}
[Serializable] public class SysInfo {public long sunrise; public long sunset;}
[Serializable] public class WeatherResponse {
    public WeatherInfo[] weather;
    public MainInfo main;
    public CloudInfo clouds;
    public SysInfo sys;
    public long dt;
    public int timezone;
    public string name;
}

public class WeatherManager : MonoBehaviour 
{
    [Header("Settings")]
    [SerializeField] private string apiKey = "API_KEY";
    public string[] cities = { "Orlando,us", "Tokyo,jp", "Reykjavik,is", "Dubai,ae", "Sydney,au" };
    public int currentCityIndex = 0;
    public Light sun;
    public Material skyDay, skyNight, skySunny, skySunless, skyRainy, skySnowy, skySunrise, skySunset;
    public Color clearColor = new Color(1f, 0.96f, 0.84f);
    public Color cloudyColor = new Color(0.75f, 0.78f, 0.82f);
    public Color nightColor = new Color(0.25f, 0.30f, 0.50f);
    public Color twilightColor = new Color(1f, 0.55f, 0.30f);

    private const string urlTemplate = "https://images.unsplash.com/photo-1792552728426-01971d490df1?q=80&w=736&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=NHwxMjA3fDA%3D";

    private void Start() {RefreshWeather();}

    public void SetCity(int index) {currentCityIndex = Mathf.Clamp(index, 0, cities.Length - 1); RefreshWeather();}

    public void RefreshWeather() {
        StopAllCoroutines();
        StartCoroutine(GetWeatherJSON(cities[currentCityIndex], OnJSONDataLoaded));
    }
    private IEnumerator CallAPI(string url, Action<string> callback) {
        using (UnityWebRequest request = UnityWebRequest.Get(url)) 
        {yield return request.SendWebRequest();{callback(request.downloadHandler.text);}}
    }
    public IEnumerator GetWeatherJSON(string city, Action<string> callback) {
        string key = apiKey.Trim();
        string url = string.Format(urlTemplate, UnityWebRequest.EscapeURL(city.Trim()), key);
        return CallAPI(url, callback);
    }
    public void OnJSONDataLoaded(string data) 
    {
        WeatherResponse weather = JsonUtility.FromJson<WeatherResponse>(data);
        ApplyWeather(weather);
    }
    private void ApplyWeather(WeatherResponse weather) {
        string condition = weather.weather != null && weather.weather.Length > 0 ? weather.weather[0].main : "Clear";
        long now = weather.dt;
        const long twilight = 45 * 60;
        bool isNight = now < weather.sys.sunrise - twilight || now > weather.sys.sunset + twilight;
        bool nearSunrise = Math.Abs(now - weather.sys.sunrise) <= twilight;
        bool nearSunset = Math.Abs(now - weather.sys.sunset) <= twilight;
        Material sky;
        float intensity;
        Color color;
        bool rain = condition == "Rain" || condition == "Drizzle" || condition == "Thunderstorm";
        bool snow = condition == "Snow";
        bool cloudy = condition == "Clouds" || condition == "Mist" || condition == "Fog" || condition == "Haze";

        if (nearSunrise){sky = skySunrise; intensity = 0.7f; color = twilightColor;}
        else if (nearSunset){sky = skySunset; intensity = 0.7f; color = twilightColor;}
        else if (isNight){sky = skyNight; intensity = 0.15f; color = nightColor;}
        else if (rain){sky = skyRainy; intensity = 0.4f; color = cloudyColor;}
        else if (snow){sky = skySnowy; intensity = 0.6f; color = cloudyColor;}
        else if (cloudy){sky = skySunless; intensity = Mathf.Lerp(1f, 0.5f, weather.clouds.all / 100f); color = cloudyColor;}
        else{ sky = skySunny; intensity = 1.2f; color = clearColor;}

        RenderSettings.skybox = sky;
        DynamicGI.UpdateEnvironment();
        sun.intensity = intensity;
        sun.color = color;
    }
}