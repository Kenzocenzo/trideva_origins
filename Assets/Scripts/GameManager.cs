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
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        UpdateUI();
    }

    public void AddFlowers(int amount)
    {
        flowerCount += amount;

        UpdateUI();

        if (flowerCount >= 5)
        {
   
            

            onFiveFlowers?.Invoke();
            
        }
    }

    void UpdateUI()
    {
        flowerText.text = flowerCount.ToString() +"/5";
    }
}