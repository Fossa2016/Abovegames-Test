using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GalleryCell : MonoBehaviour, IPointerClickHandler
{
    public Action<Sprite> OnSpriteDownloaded;

    [SerializeField] private Image _image;
    [SerializeField] private bool _test;
    [SerializeField] private GameObject _premiumBadge;

    private GalleryItem _item;
    private ImageLoader _loader;
    private RectTransform _visiblePoint;
    private OpenImagePopup _openImagePopup;
    private PopupPremium _premiumPopup;
    private bool _loadingStarted;

    // DI
    public void Setup(GalleryItem item, ImageLoader loader, RectTransform visiblePoint, OpenImagePopup imagePopup, PopupPremium premiumPopup)
    {
        _item = item;
        _loader = loader;
        _visiblePoint = visiblePoint;
        _openImagePopup = imagePopup;
        _premiumPopup = premiumPopup;

        _premiumBadge.SetActive(item.isPremium);
        _image.sprite = null;
        _loadingStarted = false;
    }


    private void Update()
    {
        if (_loadingStarted) return;

        if (IsVisible())
        {
            _loadingStarted = true;
            StartCoroutine(_loader.Load(_item, sprite =>
            {
                _image.sprite = sprite;
                OnSpriteDownloaded?.Invoke(sprite);
            }));
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!_item.isPremium)
        {
            _openImagePopup.AdjustPopup(this, _image.sprite);
            _openImagePopup.Open();
        }
        else
        {
            _premiumPopup.Open();
        }
    }

    private bool IsVisible()
    {
        return transform.position.y > _visiblePoint.position.y;
    }
}
