
public class GalleryItem
{
    public int id;
    public string url;
    public bool isPremium;

    public GalleryItem(int id)
    {
        this.id = id;
        url = $"http://data.ikppbb.com/test-task-unity-data/pics/{id}.jpg";
        isPremium = id % 4 == 0;
    }
}

