using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI MoneyDisplayText;
    [SerializeField] private TextMeshProUGUI HealthDisplayText;
    [SerializeField] private Image toggleImage;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static void UpdateMoneyDisplay(string text)
    {
        if (Instance != null)
        {
            Instance.MoneyDisplayText.text = text;
        }
    }

    public static void UpdateHealthDisplay(string text)
    {
        if (Instance != null)
        {
            Instance.HealthDisplayText.text = text;
        }
    }


    public static void FadeInImage(string StatusText)
    {
        if (Instance != null && Instance.toggleImage != null)
        {
            Instance.toggleImage.enabled = true;
            Instance.StartCoroutine(Instance.FadeImage(0f, 215f));

            TextMeshProUGUI statusText = Instance.toggleImage.GetComponentInChildren<TextMeshProUGUI>();
            if (statusText != null)
            {
                statusText.text = StatusText;
            }
        }
    }

    public static void FadeOutImage()
    {
        if (Instance != null && Instance.toggleImage != null)
        {
            Instance.StartCoroutine(Instance.FadeImage(215f, 0f));
        }
    }


    private IEnumerator FadeImage(float startAlpha, float endAlpha)
    {
        float duration = 1.5f; // Час анімації
        float elapsedTime = 0f;

        Color color = toggleImage.color;
        color.a = startAlpha / 255f;
        toggleImage.color = color;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration) / 255f;
            color.a = newAlpha;
            toggleImage.color = color;
            yield return null;
        }

        // Гарантуємо точне кінцеве значення alpha
        color.a = endAlpha / 255f;
        toggleImage.color = color;
    }
}
