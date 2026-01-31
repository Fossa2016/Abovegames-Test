using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class ImageLoader : MonoBehaviour
{
    private ImageCache _cache = new();

    public IEnumerator Load(
        GalleryItem item,
        System.Action<Sprite> onLoaded)
    {
        if (_cache.TryGet(item.id, out var cached))
        {
            onLoaded?.Invoke(cached);
            yield break;
        }

        using var req = UnityWebRequestTexture.GetTexture(item.url);
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
            yield break;

        Texture2D tex = DownloadHandlerTexture.GetContent(req);
        Sprite sprite = Sprite.Create(
            tex,
            new Rect(0, 0, tex.width, tex.height),
            new Vector2(0.5f, 0.5f));

        _cache.Add(item.id, sprite);
        onLoaded?.Invoke(sprite);
    }
}
