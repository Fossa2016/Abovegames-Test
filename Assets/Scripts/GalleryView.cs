using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class GalleryView : MonoBehaviour
{
    [SerializeField] private GridLayoutGroup _grid;
    [SerializeField] private GalleryCell _cellPrefab;
    [SerializeField] private ImageLoader _loader;
    [SerializeField] private RectTransform _viewport;
    [SerializeField] private RectTransform _visiblePoint;
    [SerializeField] private ScrollRect _scrollRect;
    [SerializeField] private OpenImagePopup _openImagePopup;
    [SerializeField] private PopupPremium _popupPremium;

    private readonly List<GalleryCell> _cells = new();

    public void Show(List<GalleryItem> items)
    {
        EnsurePool(items.Count);

        for (int i = 0; i < _cells.Count; i++)
        {
            if (i < items.Count)
            {
                _cells[i].gameObject.SetActive(true);
                _cells[i].Setup(items[i], _loader, _visiblePoint, _openImagePopup, _popupPremium);
            }
            else
            {
                _cells[i].gameObject.SetActive(false);
            }
        }

        _scrollRect.verticalNormalizedPosition = 1f;
    }

    private void EnsurePool(int count)
    {
        while (_cells.Count < count)
        {
            var cell = Instantiate(_cellPrefab, _grid.transform);
            _cells.Add(cell);
        }
    }
}
