using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(GridLayoutGroup))]
public class GridController : MonoBehaviour
{
    [SerializeField] private int phoneColumns = 2;
    [SerializeField] private int tabletColumns = 3;
    [SerializeField] private GridLayoutGroup _grid;
    [SerializeField] private RectTransform _rect;

    private void Awake()
    {
        UpdateGrid();
    }

    private void OnRectTransformDimensionsChange()
    {
        UpdateGrid();
    }

    private void UpdateGrid()
    {
        int columns = IsTablet() ? tabletColumns : phoneColumns;
        _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        _grid.constraintCount = columns;

        float width = _rect.rect.width;
        float spacing = _grid.spacing.x;
        float padding = _grid.padding.left + _grid.padding.right;

        float cellWidth = (width - padding - spacing * (columns - 1)) / columns;

        _grid.cellSize = new Vector2(cellWidth, cellWidth); // квадратные
    }

    private bool IsTablet()
    {
        float ratio = (float)Screen.width / Screen.height;
        return ratio > 0.6f;
    }
}
