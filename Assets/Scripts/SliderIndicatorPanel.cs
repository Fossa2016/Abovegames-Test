using System.Collections.Generic;
using UnityEngine;

public class SliderIndicatorPanel : MonoBehaviour
{
    private int _amountSliders;
    private List<SliderIndicatorPoint> _listPoints = new();

    private static SliderIndicatorPoint _prefubPoint;

    private void Awake()
    {
        _prefubPoint = Resources.Load<SliderIndicatorPoint>(C.Paths.PrefubSliderIndicatorPoint);
    }

    public void Initialize(int amountSliders)
    {
        if (amountSliders == 0) return;

        _amountSliders = amountSliders;

        for (int i = 0; i < _amountSliders; i++)
        {
            _listPoints.Add(Instantiate(_prefubPoint, transform));
        }

        _listPoints[0].SelectPoint();

    }

    public void SyncWithCurrentSlider(int currentSlider)
    {
        if (currentSlider == -1) return;

        _listPoints[currentSlider].SelectPoint();

        for (int i = 0; i < _listPoints.Count; i++)
        {
            if (i == currentSlider) continue;

            _listPoints[i].DeselectPoint();
        }
    }
}
