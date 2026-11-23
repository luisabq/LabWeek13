using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

// Downloads each image once, stores it, and hands the stored Texture2D to everyone who asks.
public class ImageManager : MonoBehaviour {
    public static ImageManager Instance { get; private set; }
    void Awake() {
        // Billboards use this shared manager instead of creating their own download logic.
        Instance = this;
    }

    private readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();
    // Billboards that ask while a download is still running wait here instead of re-downloading
    private readonly Dictionary<string, List<Action<Texture2D>>> pending =
        new Dictionary<string, List<Action<Texture2D>>>();

    public void GetWebImage(string url, Action<Texture2D> callback) {
        if (cache.TryGetValue(url, out Texture2D stored)) {
            Debug.Log($"[ImageManager] CACHE HIT: {url}");
            callback(stored);
            return;
        }
        if (pending.TryGetValue(url, out var waiting)) {
            // Share one in-progress request with every billboard using the same URL.
            waiting.Add(callback);
            return;
        }
        Debug.Log($"[ImageManager] DOWNLOADING: {url}");
        pending[url] = new List<Action<Texture2D>> { callback };
        StartCoroutine(DownloadImage(url));
    }

    private IEnumerator DownloadImage(string url) {
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(url)) {
            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success) {
                Debug.LogError($"Image failed ({url}): {request.error}");
                pending.Remove(url);
                yield break;
            }
            Texture2D tex = DownloadHandlerTexture.GetContent(request);
            cache[url] = tex;
            // Notify all requesters once the texture is ready, then clear the waiting list.
            foreach (var cb in pending[url]) cb(tex);
            pending.Remove(url);
        }
    }
}
