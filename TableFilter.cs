using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TableFilter : MonoBehaviour
{
    [System.Serializable]
    public class CategoryColor
    {
        public string categoryName;
        public Color categoryColor;
    }

    [Header("Настройки категорий")]
    [SerializeField] private List<CategoryColor> categories;

    private ElementCell[] _allElements;
    private string _currentActiveCategory = "";

    private void Start()
    {
        _allElements = FindObjectsByType<ElementCell>(FindObjectsSortMode.None);
    }

    public void FilterByCategory(string category)
    {
        if (_allElements == null) return;

        if (_currentActiveCategory == category)
        {
            ResetFilter();
            return;
        }

        _currentActiveCategory = category;

        foreach (var element in _allElements)
        {
            if (element == null) continue;

            if (!string.IsNullOrEmpty(element.Category) &&
                element.Category.Equals(category, System.StringComparison.OrdinalIgnoreCase))
            {
                element.Highlight();
            }
            else
            {
                element.Dim();
            }
        }
    }

    public void ResetFilter()
    {
        _currentActiveCategory = "";
        foreach (var element in _allElements)
        {
            element.ResetVisuals();
        }
    }
}