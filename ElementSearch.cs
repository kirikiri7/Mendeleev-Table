using UnityEngine;
using TMPro;
using System.Linq;

public class ElementSearch : MonoBehaviour
{
    [SerializeField] private GameObject clearButton;
    [Header("UI & Камера")]
    [SerializeField] private TMP_InputField searchInput;
    [SerializeField] private TableCamera cameraController;

    [Header("Менеджеры")]
    [SerializeField] private UIManager uiManager;

    private ElementCell[] allCells;


    private void Start()
    {
        allCells = FindObjectsByType<ElementCell>(FindObjectsSortMode.None);
        searchInput.onValueChanged.AddListener(OnSearchChanged);
    }

    private void OnSearchChanged(string query)
    {
        if (clearButton != null)
        {
            clearButton.SetActive(!string.IsNullOrEmpty(query));
        }

        if (string.IsNullOrWhiteSpace(query)) return;
        string cleanQuery = query.Trim().ToLower();
        ElementCell targetCell = allCells.FirstOrDefault(cell =>
            cell._myData.symbol.ToLower() == cleanQuery ||
            cell._myData.name.ToLower().StartsWith(cleanQuery)
        );
        if (targetCell != null)
        {
            cameraController.FocusOnElement(targetCell.transform);
            uiManager.ShowElementInfo(targetCell._myData);
        }
    }
    public void ClearSearch()
    {
        if (searchInput != null)
        {
            searchInput.text = string.Empty;
        }
        if (cameraController != null)
        {
            cameraController.ResetCameraPosition(); 
        }
        if (searchInput != null)
        {
            searchInput.text = string.Empty;
        }
        if (cameraController != null)
        {
            cameraController.ResetCameraPosition();
        }
        if (uiManager != null)
        {
            uiManager.ClosePanel();
        }
    }
}