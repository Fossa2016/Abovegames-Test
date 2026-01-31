using UnityEngine;
using UnityEngine.UI;

public class OpenImagePopup : Popup
{

    [SerializeField] private Image _image;
    [SerializeField] private GalleryCell _cell;

    public void AdjustPopup(GalleryCell cell, Sprite sprite)
    {
        SetImage(sprite);
        _cell = cell;
    }

    public override void Open()
    {
        base.Open();
        _cell.OnSpriteDownloaded += SetImage;
    }
    public override void Close()
    {
        base.Close();
        _cell.OnSpriteDownloaded -= SetImage;
    }

    private void SetImage(Sprite sprite)
    {
        _image.sprite = sprite;
    }

}
