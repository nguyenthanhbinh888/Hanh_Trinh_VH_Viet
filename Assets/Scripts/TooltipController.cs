using UnityEngine;
using TMPro;

public class TooltipController : MonoBehaviour
{
    public static TooltipController Instance { get; private set; }

    public RectTransform tooltipRoot;   // ItemTooltip
    public TMP_Text tooltipText;        // TooltipText
    public Vector2 offset = new Vector2(10f, -10f);

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (tooltipRoot != null)
            tooltipRoot.gameObject.SetActive(false);
    }

    public void Show(string text, Vector2 screenPos)
    {
        if (tooltipRoot == null || tooltipText == null) return;

        tooltipText.text = text;
        tooltipRoot.gameObject.SetActive(true);
        tooltipRoot.position = screenPos + offset;
    }

    public void Hide()
    {
        if (tooltipRoot == null) return;
        tooltipRoot.gameObject.SetActive(false);
    }
}
