using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartMenuManager : MonoBehaviour
{
    public Button pl;
    public Button eng;
    public string nextSceneName;
    private void Start()
    {
        string lang = PlayerPrefs.GetString("LANG", "pl");
        if (lang == "pl")
        {
            pl.onClick.Invoke();
        }
        else
        {
            eng.onClick.Invoke();
        }
    }
    public void startGame()
    {
        SceneManager.LoadScene(nextSceneName);
    }
    public void setLanguage(string language)
    {
        PlayerPrefs.SetString("LANG", language);
        PlayerPrefs.Save();
    }
}
