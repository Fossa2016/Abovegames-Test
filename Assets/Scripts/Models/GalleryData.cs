using System.Collections.Generic;

public class GalleryData
{
    public List<GalleryItem> Items { get; }

    public GalleryData()
    {
        Items = new List<GalleryItem>();
        for (int i = 1; i <= 66; i++)
            Items.Add(new GalleryItem(i));
    }
}

