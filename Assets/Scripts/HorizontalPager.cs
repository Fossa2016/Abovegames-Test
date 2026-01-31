using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class HorizontalPager : MonoBehaviour
{
    public int currentPageIndexLogical = 0;

    [SerializeField] private RectTransform _viewport;
    [SerializeField] private RectTransform _content;
    [SerializeField] private List<RectTransform> _pages;
    [SerializeField] private ScrollRect _scrollRect;
    [SerializeField] private float _snapSpeed = 10f;
    [SerializeField] private SliderIndicatorPanel _indicatorPanel;

    private bool _snapping;
    private float _periodAutoscroll = 5f;
    private float _targetNormalizedPos;
    private bool _isAutoscrolling;



    private void Start()
    {
        Resize();

        // стартуем на первой –≈јЋ№Ќќ… странице
        float step = 1f / (_pages.Count - 1);
        _scrollRect.horizontalNormalizedPosition = step;

        _indicatorPanel.Initialize(_pages.Count - 2);
        _indicatorPanel.SyncWithCurrentSlider(currentPageIndexLogical);

        StartCoroutine(AutoScroll());
    }

    private void Update()
    {
        if (!_snapping) return;

        _scrollRect.horizontalNormalizedPosition = Mathf.Lerp(
            _scrollRect.horizontalNormalizedPosition,
            _targetNormalizedPos,
            Time.deltaTime * _snapSpeed
        );

        if (Mathf.Abs(_scrollRect.horizontalNormalizedPosition - _targetNormalizedPos) < 0.001f)
        {
            _snapping = false;

            _isAutoscrolling = false;

            HandleLoop();

            currentPageIndexLogical = GetCurrentPage();
            _indicatorPanel.SyncWithCurrentSlider(currentPageIndexLogical);
        }
    }


    private void LateUpdate()
    {
        if (_snapping) return;
        HandleLoop();
    }
    public void OnEndDrag()
    {
        if (_isAutoscrolling) return;

        float step = 1f / (_pages.Count - 1);

        _targetNormalizedPos =
            Mathf.Round(_scrollRect.horizontalNormalizedPosition / step) * step;

        _snapping = true;
    }

    private void OnRectTransformDimensionsChange()
    {
        Resize();
    }

    private void Resize()
    {
        float w = _viewport.rect.width;
        float h = _viewport.rect.height;

        for (int i = 0; i < _pages.Count; i++)
        {
            _pages[i].sizeDelta = new Vector2(w, h);
            _pages[i].anchoredPosition = new Vector2(w * i, 0);
        }
    }

    private int GetCurrentPage() // возвращаем Ћќ√»„≈— »≈! индексы
    { 
        float pageWidth = _viewport.rect.width; 
        float pos = Mathf.Abs(_content.anchoredPosition.x);

        int page = Mathf.RoundToInt(pos / pageWidth);

        if (page == 0)
        {
            return _pages.Count - 3;
        }

        if (page == _pages.Count - 1)
        {
            return 0;
        }

        return page - 1;
    }

    private void HandleLoop()
    {
        float step = 1f / (_pages.Count - 1);
        float pos = _scrollRect.horizontalNormalizedPosition;

        // ушли влево на левый дубликат
        if (pos <= 0f)
        {
            _scrollRect.horizontalNormalizedPosition = 1f - step;
        }
        // ушли вправо на правый дубликат
        else if (pos >= 1f)
        {
            _scrollRect.horizontalNormalizedPosition = step;
        }
    }

    private IEnumerator AutoScroll()
    {
        while (true)
        {
            yield return new WaitForSeconds(_periodAutoscroll);
            GoNext();
        }
    }

    private void GoNext()
    {
        _isAutoscrolling = true;

        currentPageIndexLogical++;

        int realCount = _pages.Count - 2;
        if (currentPageIndexLogical >= realCount)
            currentPageIndexLogical = 0;

        float step = 1f / (_pages.Count - 1);
        _targetNormalizedPos = step * (currentPageIndexLogical + 1);

        _snapping = true;
    }

}

