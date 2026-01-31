using System.Collections.Generic;
using System.Linq;

public static class GalleryFilter
{
    public enum GalleryTab
    {
        All,
        Odd,
        Even
    }

    public static List<GalleryItem> Apply(
        List<GalleryItem> items,
        GalleryTab tab)
    {
        switch (tab)
        {
            case GalleryTab.Odd:
                return items.Where(i => i.id % 2 == 1).ToList();
            case GalleryTab.Even:
                return items.Where(i => i.id % 2 == 0).ToList();
            default:
                return items;
        }
    }
}
