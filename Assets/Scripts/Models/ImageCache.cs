using System.Collections.Generic;
using UnityEngine;

public class ImageCache
{
    private Dictionary<int, Sprite> _cache = new();

    public bool TryGet(int id, out Sprite sprite)
        => _cache.TryGetValue(id, out sprite);

    public void Add(int id, Sprite sprite)
        => _cache[id] = sprite;
}
