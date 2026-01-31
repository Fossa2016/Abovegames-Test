using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class ToggleTextColor : MonoBehaviour
{
    [SerializeField] private Toggle _toggle;
    [SerializeField] private List<TextMeshProUGUI> _mainLabeles;
    [SerializeField] private List<TextMeshProUGUI> _additionalLabeles;

    [SerializeField] private Color _onColorMainL = Color.red;
    [SerializeField] private Color _offColorMainL = Color.green;
    [SerializeField] private Color _onColorAdditionalL = Color.red;
    [SerializeField] private Color _offColorAdditionalL = Color.green;

    private void Awake()
    {
        _toggle.onValueChanged.AddListener(OnToggleChanged);
        OnToggleChanged(_toggle.isOn); // начальное состояние
    }

    private void OnDestroy()
    {
        _toggle.onValueChanged.RemoveListener(OnToggleChanged);
    }

    private void OnToggleChanged(bool isOn)
    {
        foreach (TextMeshProUGUI label in _mainLabeles)
        {
            label.color = isOn ? _onColorMainL : _offColorMainL;            
        }       
        
        foreach (TextMeshProUGUI label in _additionalLabeles)
        {
            label.color = isOn ? _onColorAdditionalL : _offColorAdditionalL;            
        }
    }
}
