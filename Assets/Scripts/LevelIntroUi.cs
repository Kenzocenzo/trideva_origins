using System.Collections;
using TMPro;
using UnityEngine;

public class LevelIntroUI : MonoBehaviour
{
    public static LevelIntroUI Instance;

    [Header("UI")]
    public CanvasGroup group;
    public TMP_Text text;

    [Header("Settings")]
    [TextArea(2, 5)]
    public string introTextPL;

    [TextArea(2, 5)]
    public string introTextEN;

    private bool active;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        

        Show();
    }

    public void Show()
    {
        active = true;

        group.alpha = 1f;
        group.blocksRaycasts = true;

        switch (PlayerPrefs.GetString("LANG", "pl"))
        {
            case "pl":
                text.text = introTextPL;
                break;

            case "eng":
                text.text = introTextEN;
                break;
        }

        Time.timeScale = 0f; //  pauza gry
    }

    private void Update()
    {
        if (!active) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            Hide();
        }
    }

    void Hide()
    {
        active = false;

        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        float t = 0f;
        float duration = 0.3f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;

            group.alpha = Mathf.Lerp(1f, 0f, t / duration);

            yield return null;
        }

        group.alpha = 0f;
        group.blocksRaycasts = false;

        Time.timeScale = 1f; //  odblokuj grê
    }
}