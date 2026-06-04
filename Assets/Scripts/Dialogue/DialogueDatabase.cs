using System.Collections.Generic;
using UnityEngine;

public class DialogueDatabase : MonoBehaviour
{
    public static DialogueDatabase Instance;

    private Dictionary<string, DialogueData> data;

    [SerializeField] private string lang = "pl";

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        lang = PlayerPrefs.GetString("LANG", "pl");
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load(lang);
    }

    public void Load(string language)
    {
        TextAsset file =
        Resources.Load<TextAsset>($"Localization/dialogues_{language}");

        if (file == null)
        {
            Debug.LogError($" Nie znaleziono pliku dialogues_{language}");
            return;
        }

        Debug.Log($" JSON loaded: dialogues_{language}");
        Debug.Log(file.text); //  FULL JSON

        DialogueDatabaseWrapper wrapper =
            JsonUtility.FromJson<DialogueDatabaseWrapper>(file.text);

        data = new Dictionary<string, DialogueData>();

        foreach (var d in wrapper.dialogues)
        {
            data.Add(d.id, d);
            Debug.Log($" Dialogue registered: {d.id}");
        }
    }

    public DialogueData Get(string id)
    {
        return data[id];
    }
}