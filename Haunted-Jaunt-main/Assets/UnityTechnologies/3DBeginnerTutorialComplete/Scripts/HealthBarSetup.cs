using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarSetup : MonoBehaviour
{
    public PlayerHealth playerHealth;
    private Canvas m_Canvas;
    private Slider m_HealthSlider;
    private Image m_FillImage;

    void Start()
    {
        CreateHealthBarUI();
    }

    void CreateHealthBarUI()
    {
        // Create Canvas
        GameObject canvasObject = new GameObject("HealthBarCanvas");
        m_Canvas = canvasObject.AddComponent<Canvas>();
        m_Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        // Create Health Bar Background
        GameObject backgroundObject = new GameObject("HealthBarBackground");
        backgroundObject.transform.SetParent(canvasObject.transform);
        Image backgroundImage = backgroundObject.AddComponent<Image>();
        backgroundImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

        RectTransform backgroundRect = backgroundObject.GetComponent<RectTransform>();
        backgroundRect.anchorMin = new Vector2(0.05f, 0.9f);
        backgroundRect.anchorMax = new Vector2(0.3f, 0.95f);
        backgroundRect.offsetMin = Vector2.zero;
        backgroundRect.offsetMax = Vector2.zero;

        // Create Slider
        GameObject sliderObject = new GameObject("HealthSlider");
        sliderObject.transform.SetParent(canvasObject.transform);
        m_HealthSlider = sliderObject.AddComponent<Slider>();
        m_HealthSlider.minValue = 0f;
        m_HealthSlider.maxValue = 1f;
        m_HealthSlider.value = 1f;

        RectTransform sliderRect = sliderObject.GetComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0.05f, 0.9f);
        sliderRect.anchorMax = new Vector2(0.3f, 0.95f);
        sliderRect.offsetMin = Vector2.zero;
        sliderRect.offsetMax = Vector2.zero;

        // Create Fill Area
        GameObject fillAreaObject = new GameObject("FillArea");
        fillAreaObject.transform.SetParent(sliderObject.transform);
        RectTransform fillAreaRect = fillAreaObject.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.offsetMin = new Vector2(5, 5);
        fillAreaRect.offsetMax = new Vector2(-5, -5);

        // Create Fill
        GameObject fillObject = new GameObject("Fill");
        fillObject.transform.SetParent(fillAreaObject.transform);
        m_FillImage = fillObject.AddComponent<Image>();
        m_FillImage.color = Color.green;

        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        // Assign fill to slider
        m_HealthSlider.fillRect = fillRect;
        m_HealthSlider.targetGraphic = m_FillImage;

        // Assign to PlayerHealth
        if (playerHealth != null)
        {
            playerHealth.healthSlider = m_HealthSlider;
            playerHealth.fillImage = m_FillImage;
        }
    }
}
