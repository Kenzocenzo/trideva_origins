using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFader : MonoBehaviour
{
    public static SceneFader Instance;

    public CanvasGroup fadeGroup;
    public float fadeSpeed = 1f;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        fadeGroup.alpha = 0f;
    }

    public void FadeToScene(string sceneName)
    {
        StartCoroutine(FadeOutIn(sceneName));
    }

    IEnumerator FadeOutIn(string sceneName)
    {
        // FADE TO BLACK
        yield return StartCoroutine(Fade(1f));

        // LOAD SCENE
        SceneManager.LoadScene(sceneName);

        yield return null;

        // FADE BACK
        yield return StartCoroutine(Fade(0f));
    }

    IEnumerator Fade(float target)
    {
        float start = fadeGroup.alpha;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * fadeSpeed;

            fadeGroup.alpha = Mathf.Lerp(start, target, t);

            yield return null;
        }

        fadeGroup.alpha = target;
    }
}