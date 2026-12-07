using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic; 

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Настройки Панели")]
    public CanvasGroup panelCanvasGroup;
    public Image panelBackground; 
    public float fadeSpeed = 8f;

    [Header("Текстовые поля")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI symbolText;
    public TextMeshProUGUI massText;
    public TextMeshProUGUI categoryText;
    public TextMeshProUGUI stateText;
    public TextMeshProUGUI descriptionText;

    [Header("Настройка Цветов")]
    public Color defaultColor = new Color(0.2f, 0.2f, 0.2f, 0.9f); 
    public List<CategoryColor> categoryColors;

    private Coroutine fadeCoroutine;
    [System.Serializable]
    public struct CategoryColor
    {
        public string categoryName; 
        public Color color;         
    }

    void Awake()
    {
        Instance = this;
        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.alpha = 0f;
            panelCanvasGroup.blocksRaycasts = false;
        }
    }

    public void ShowElementInfo(ElementData data)
    {
        if (data == null) return;

        nameText.text = data.name;
        symbolText.text = data.symbol;
        massText.text = $"Масса: {data.atomicMass}";
        descriptionText.text = data.description;
        if (categoryText != null) categoryText.text = data.category;
        if (stateText != null) stateText.text = data.state;
        if (panelBackground != null)
        {
            Color newColor = defaultColor;
            foreach (var item in categoryColors)
            {
                if (data.category.ToLower().Contains(item.categoryName.ToLower()))
                {
                    newColor = item.color;
                    break; 
                }
            }
            panelBackground.color = newColor;
        }
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadePanel(1f));
    }

    public void ClosePanel()
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadePanel(0f));
    }

    IEnumerator FadePanel(float targetAlpha)
    {
        while (!Mathf.Approximately(panelCanvasGroup.alpha, targetAlpha))
        {
            panelCanvasGroup.alpha = Mathf.MoveTowards(panelCanvasGroup.alpha, targetAlpha, fadeSpeed * Time.deltaTime);
            yield return null;
        }
        panelCanvasGroup.alpha = targetAlpha;
        panelCanvasGroup.blocksRaycasts = (targetAlpha > 0.01f);
    }
}