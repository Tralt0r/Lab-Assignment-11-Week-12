using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class WebImageLoader : MonoBehaviour {

    private static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();

    private static readonly Dictionary<string, List<Action<Texture2D>>> pending =
        new Dictionary<string, List<Action<Texture2D>>>();

    public static WebImageLoader Instance { get; private set; }

    private void Awake() { Instance = this; }

    public void GetWebImage(string url, Action<Texture2D> callback) {

        if (cache.TryGetValue(url, out Texture2D tex)) {callback(tex); return;}

        if (pending.TryGetValue(url, out var waiting)) {waiting.Add(callback); return;}

        pending[url] = new List<Action<Texture2D>> { callback };
        StartCoroutine(DownloadImage(url, texture => {
            cache[url] = texture;
            foreach (var callback in pending[url]) callback(texture);
            pending.Remove(url);
        }));
    }

    private IEnumerator DownloadImage(string url, Action<Texture2D> callback) {
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(url)) {
            request.SetRequestHeader("User-Agent", "assignment");
            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success) {
                Debug.LogError($"image download failed ({url}): {request.error}");
                pending.Remove(url);
                yield break;
            }
            callback(DownloadHandlerTexture.GetContent(request));
        }
    }
}