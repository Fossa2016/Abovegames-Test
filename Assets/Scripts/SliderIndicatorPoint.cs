using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SliderIndicatorPoint : MonoBehaviour
{
    [SerializeField] private Image _selectedImage;

    public void SelectPoint()
    {
        _selectedImage.gameObject.SetActive(true);
    }
    public void DeselectPoint()
    {
        _selectedImage.gameObject.SetActive(false);
    }
}
