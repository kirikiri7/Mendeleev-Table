using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class ElementCell : MonoBehaviour
{

    [Header("UI Links (Legacy Text)")]
    public string Category { get; private set; }

    [Header("3D Модель ячейки")]
    [SerializeField] private Renderer cellRenderer;
    private Color _originalColor;

    [SerializeField] private SpriteRenderer spriteRenderer;

    public ElementData _myData;
    public void Configure(ElementData data)
    {
        Category = data.category;
        _myData = data;

        gameObject.name = $"[{data.atomicNumber}] {data.symbol}";
    }

    private void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
        if (_myData != null)
        {
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowElementInfo(_myData);
            }
            TableCamera cam = FindAnyObjectByType<TableCamera>();
            if (cam != null)
            {
                cam.FocusOnElement(this.transform);
            }
        }
    }
    private void Awake()
    {
        if (cellRenderer == null)
            cellRenderer = GetComponentInChildren<Renderer>();
        if (cellRenderer != null)
        {
            _originalColor = cellRenderer.material.color;
        }
    }
    public void Highlight()
    {
        if (cellRenderer != null)
        {
            cellRenderer.material.color = _originalColor;
        }
    }
    public void Dim()
    {
        if (cellRenderer != null)
        {
            cellRenderer.material.color = _originalColor * 0.3f;
        }
    }
    public void ResetVisuals()
    {
        Highlight();
    }
}
