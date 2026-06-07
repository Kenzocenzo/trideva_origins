using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class CreditsController : MonoBehaviour
{
    public RectTransform playerName;
    public RectTransform credits;
    public RectTransform canvasRect;
    public float speed = 100f;
    public float gap = 300f;
    public int gowno = 0;

    public float startDelay = 3f;
    public float endOffset = 200f;
    public string nextSceneName = "MainMenu";

    private bool started;
    private bool finished;

    void Start()
    {
        playerName.GetComponent<TextMeshProUGUI>().text = FormatName(System.Environment.UserName)+"?";

        playerName.anchoredPosition = Vector2.zero;
        credits.anchoredPosition = new Vector2(-82, -canvasRect.rect.height);

        StartCoroutine(BeginAfterDelay());
    }

    IEnumerator BeginAfterDelay()
    {
        yield return null;
        yield return new WaitForSeconds(startDelay);
        started = true;
    }

    void Update()
    {
        if (!started || finished) return;

        playerName.anchoredPosition += Vector2.up * speed * Time.deltaTime;
        credits.anchoredPosition += Vector2.up * speed * Time.deltaTime;

        float desiredCreditsY = playerName.anchoredPosition.y - canvasRect.rect.height/2;
        credits.anchoredPosition = new Vector2(-82, desiredCreditsY);

        if (credits.anchoredPosition.y > canvasRect.rect.height + endOffset)
        {
            finished = true;
            StartCoroutine(SwitchScene());
        }
    }

    IEnumerator SwitchScene()
    {
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene(nextSceneName);
    }

    string FormatName(string name)
    {
        if (string.IsNullOrEmpty(name))
            return "Gracz";

        name = name.Trim();

        if (name.Length == 1)
            return name.ToUpper();

        return char.ToUpper(name[0]) + name.Substring(1).ToLower();
    }
}