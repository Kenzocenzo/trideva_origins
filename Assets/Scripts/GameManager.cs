using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Flowers")]
    public int flowerCount = 0;

    [Header("UI")]
    public TextMeshProUGUI flowerText;

    [Header("Events")]
    public UnityEvent onFiveFlowers;

    private bool fiveFlowersTriggered = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        UpdateUI();
    }

    public void AddFlowers(int amount)
    {
        flowerCount += amount;

        UpdateUI();

        if (flowerCount >= 5 && !fiveFlowersTriggered)
        {
            fiveFlowersTriggered = true;

            onFiveFlowers?.Invoke();
            
        }
    }

    void UpdateUI()
    {
        flowerText.text = flowerCount.ToString() +"/5";
    }
}