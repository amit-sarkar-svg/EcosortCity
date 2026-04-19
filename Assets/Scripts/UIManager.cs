using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    private TextMeshProUGUI moneyText;
    private TextMeshProUGUI pollutionText;
    private TextMeshProUGUI healthText;

    void Start()
    {
        Canvas canvas = GameObject.FindFirstObjectByType<Canvas>();
        moneyText = CreateText(canvas, "MoneyText", -300f, "Money: $1000", Color.yellow);
        pollutionText = CreateText(canvas, "PollutionText", 0f, "Pollution: 0%", Color.red);
        healthText = CreateText(canvas, "HealthText", 300f, "City Health: 100%", Color.green);
    }

    TextMeshProUGUI CreateText(Canvas canvas, string name, float xPos, string defaultText, Color color)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(canvas.transform, false);

        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.text = defaultText;
        tmp.fontSize = 24;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;

        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(xPos, -30f);
        rt.sizeDelta = new Vector2(280f, 50f);

        return tmp;
    }

    void Update()
    {
        if (moneyText == null) return;
        moneyText.text = "Money: $" + Mathf.RoundToInt(GameManager.Instance.money);
        pollutionText.text = "Pollution: " + Mathf.RoundToInt(GameManager.Instance.pollution) + "%";
        healthText.text = "City Health: " + Mathf.RoundToInt(GameManager.Instance.cityHealth) + "%";
    }
}