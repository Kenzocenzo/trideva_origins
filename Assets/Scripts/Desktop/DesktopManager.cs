using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class DesktopManager : MonoBehaviour
{
    public Texture2D cursor;
    public Texture2D loadingCursor;
    [Header("Panels")]
    public GameObject bootPanel;
    public GameObject errorPanel;
    public GameObject desktopPanel;

    [Header("Fade")]
    public CanvasGroup fadeGroup;
   

    [Header("Scene")]
    public string nextSceneName = "GameScene";

    [Header("Sound")]
    public AudioSource source;
    public AudioClip errorClip;

    bool loading = false;

    void Start()
    {
        Cursor.SetCursor(
             cursor,
             Vector2.zero,
             CursorMode.Auto
         );
        fadeGroup.alpha = 0;

        ShowOnly(bootPanel);

        Invoke(nameof(ShowError), 1f);
    }

    void ShowError()
    {
        ShowOnly(errorPanel);
        source.PlayOneShot(errorClip);
    }

    public void CloseError()
    {
        ShowOnly(desktopPanel);
    }

    public void OpenApp()
    {
        if (loading)
            return;

        StartCoroutine(OpenAppRoutine());
    }

    IEnumerator OpenAppRoutine()
    {
        loading = true;

        Cursor.SetCursor(
             loadingCursor,
             Vector2.zero,
             CursorMode.Auto
         );

        yield return new WaitForSeconds(0.5f);

       
         yield return StartCoroutine(FadeToBlack());

        SceneManager.LoadScene(nextSceneName);
    }

    IEnumerator FadeToBlack()
    {
        float duration = 1f;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;

            fadeGroup.alpha = Mathf.Lerp(0f, 1f, time / duration);

            yield return null;
        }

        fadeGroup.alpha = 1f;
    }

    void ShowOnly(GameObject activePanel)
    {
        bootPanel.SetActive(false);
        errorPanel.SetActive(false);
        desktopPanel.SetActive(false);

        activePanel.SetActive(true);
    }
}