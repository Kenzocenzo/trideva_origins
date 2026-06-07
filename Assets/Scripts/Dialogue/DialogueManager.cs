using System.Collections;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static bool IsDialogueActive;
    public string pendingScene;
    public static DialogueManager Instance;
    public GameObject player;
    [Header("UI")]
    public GameObject panel;

    public TMP_Text nameText;
    public TMP_Text dialogueText;

    [Header("Portrait")]
    public RectTransform portraitContainer;
    public Image portraitImage;

    public Vector2 hiddenPos;
    public Vector2 visiblePos;

    [Header("Cutscene")]
    public Image fullscreenImage;
    public CanvasGroup fullscreenGroup;

    [Header("Player")]
    public MonoBehaviour playerMovement;

    [Header("Settings")]
    public float typingSpeed = 0.02f;

    private DialogueData current;
    private int index;
    private bool typing;
    private Coroutine typingRoutine;

    private string currentPortrait;
    private string currentSpeaker;
    public static bool JustClosedDialogue;
    private void Awake()
    {
        Instance = this;

        panel.SetActive(false);
        fullscreenGroup.alpha = 0;
    }

    private void Update()
    {
        if (!panel.activeSelf) return;

        if (Input.GetKeyDown(KeyCode.E))
            Next();
    }

    public void StartDialogue(DialogueData d)
    {
        IsDialogueActive = true;
        current = d;
        index = 0;

        panel.SetActive(true);

        LockPlayer(true);

        portraitContainer.anchoredPosition = hiddenPos;
        StartCoroutine(MovePortrait(visiblePos, 0.25f));

        Show();
    }

    void Next()
    {
        if (typing)
        {
            StopCoroutine(typingRoutine);
            dialogueText.text = current.lines[index].text;
            typing = false;
            return;
        }

        index++;

        if (index >= current.lines.Length)
        {
            End();
            return;
        }

        Show();
    }

    void Show()
    {
        var line = current.lines[index];

        if (!string.IsNullOrEmpty(line.speaker))
        {
            currentSpeaker = line.speaker;
        }

        if (current.showName)
            nameText.text = currentSpeaker;

        HandlePortrait(line);
        HandleCutscene(line);

        typingRoutine = StartCoroutine(Type(line.text));
    }

    IEnumerator Type(string t)
    {
        typing = true;
        dialogueText.text = "";

        foreach (char c in t)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        typing = false;
    }

    void HandlePortrait(DialogueLine line)
    {
        if (!current.showPortrait)
        {
            portraitImage.gameObject.SetActive(false);
            return;
        }

        portraitImage.gameObject.SetActive(true);

        if (string.IsNullOrEmpty(line.portrait))
            return;

        if (line.portrait == currentPortrait)
            return;

        currentPortrait = line.portrait;

        Sprite s = Resources.Load<Sprite>(
            $"Portraits/{line.portrait}"
        );

        portraitImage.sprite = s;
    }

    void HandleCutscene(DialogueLine line)
    {
        if (current.type != "cutscene") return;
        if (string.IsNullOrEmpty(line.fullscreenImage)) return;

        Sprite s =
            Resources.Load<Sprite>($"Cutscenes/{line.fullscreenImage}");

        fullscreenImage.sprite = s;
        fullscreenGroup.alpha = 1;
    }

    void End()
    {
        IsDialogueActive = false;
        StartCoroutine(EndRoutine());
        JustClosedDialogue = true;
        StartCoroutine(ResetCloseFlag());
        if (!string.IsNullOrEmpty(pendingScene))
        {
            SceneFader.Instance.FadeToScene(pendingScene);
            pendingScene = null;
        }
    }
    IEnumerator ResetCloseFlag()
    {
        yield return new WaitForSeconds(0.2f);
        JustClosedDialogue = false;
    }
    IEnumerator EndRoutine()
    {
        yield return MovePortrait(hiddenPos, 0.25f);

        panel.SetActive(false);

        fullscreenGroup.alpha = 0;

        LockPlayer(false);
        IsDialogueActive = false;

        index = 0;              
        current = null;          

        currentSpeaker = null;
    }

    IEnumerator MovePortrait(Vector2 target, float time)
    {
        Vector2 start = portraitContainer.anchoredPosition;

        float t = 0;

        while (t < time)
        {
            t += Time.deltaTime;

            portraitContainer.anchoredPosition =
                Vector2.Lerp(start, target, t / time);

            yield return null;
        }

        portraitContainer.anchoredPosition = target;
    }

    void LockPlayer(bool state)
    {
        playerMovement.enabled = !state;
        player.GetComponent<PlayerMovement>().stopMovement();
    }
}