using UnityEngine;

public enum WasteType
{
    Organic,
    Recyclable,
    Hazardous
}

public class Building : MonoBehaviour
{
    public WasteType wasteType;
    public float wasteAmount = 0f;
    public float wasteGenerationRate = 2f;
    public bool isWaitingForTruck = false;

    private Renderer rend;
    private Color originalColor;

    void Start()
    {
        rend = GetComponent<Renderer>();
        wasteType = (WasteType)Random.Range(0, 3);
        UpdateColor();
        originalColor = rend.material.color;
    }

    void Update()
    {
        if (!isWaitingForTruck)
        {
            wasteAmount += Time.deltaTime * wasteGenerationRate;
        }

        if (wasteAmount >= 10f)
        {
            float flash = Mathf.PingPong(Time.time * 3f, 1f);
            rend.material.color = Color.Lerp(originalColor, Color.white, flash);
        }
    }

    void UpdateColor()
    {
        switch (wasteType)
        {
            case WasteType.Organic:
                rend.material.color = new Color(0.6f, 0.4f, 0.1f);
                break;
            case WasteType.Recyclable:
                rend.material.color = new Color(0.2f, 0.6f, 1f);
                break;
            case WasteType.Hazardous:
                rend.material.color = new Color(1f, 0.3f, 0.3f);
                break;
        }
        originalColor = rend.material.color;
    }

    public float CollectWaste()
    {
        float collected = wasteAmount;
        wasteAmount = 0f;
        isWaitingForTruck = false;
        UpdateColor();
        return collected;
    }
}