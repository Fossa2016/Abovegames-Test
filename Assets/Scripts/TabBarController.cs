using UnityEngine;
using static GalleryFilter;

public class TabBarController : MonoBehaviour
{
    [SerializeField] private GalleryView _view;

    private GalleryData _data;

    void Start()
    {
        _data = new GalleryData();
        SelectTab(GalleryTab.Odd);
    }

    public void SelectTab(GalleryTab tab)
    {
        var filtered = GalleryFilter.Apply(_data.Items, tab);
        _view.Show(filtered);
    }

    public void SelectAll()
    {
        SelectTab(GalleryTab.All);
    }
    public void SelectOdds()
    {
        SelectTab(GalleryTab.Odd);
    }
    public void SelectEven()
    {
        SelectTab(GalleryTab.Even);
    }
}
