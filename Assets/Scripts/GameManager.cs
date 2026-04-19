using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public float money = 1000f;
    public float pollution = 0f;
    public float cityHealth = 100f;

    void Awake()
    {
        // ✅ SAFE SINGLETON
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // optional but pro
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        // 🌍 Pollution increase over time
        pollution += Time.deltaTime * 0.5f;
        pollution = Mathf.Clamp(pollution, 0f, 100f);

        cityHealth = 100f - pollution;

        if (pollution >= 100f)
        {
            Debug.Log("GAME OVER - City polluted!");
        }
    }

    // 💰 MONEY SYSTEM
    public void AddMoney(float amount)
    {
        money += amount;
        Debug.Log("Money: " + money);
    }

    public void SpendMoney(float amount)
    {
        money -= amount;
        Debug.Log("Money: " + money);
    }

    // 🌱 POLLUTION SYSTEM
    public void ReducePollution(float amount)
    {
        pollution -= amount;
        pollution = Mathf.Clamp(pollution, 0f, 100f);

        Debug.Log("Pollution: " + pollution);
    }

    public void IncreasePollution(float amount)
    {
        pollution += amount;
        pollution = Mathf.Clamp(pollution, 0f, 100f);

        Debug.Log("Pollution: " + pollution);
    }
}