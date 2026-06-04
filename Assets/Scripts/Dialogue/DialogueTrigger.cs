using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{

    public string startId;
    public string midId;
    public string endId;
    public string nextScene;
    public GameObject orb;
    public GameObject wall;
    public NPCDialogueState state;

    bool playerIn;
    private void Start()
    {
        orb.SetActive(false);
    }
    void Update()
    {
        if (!playerIn) return;

        if (DialogueManager.IsDialogueActive || DialogueManager.JustClosedDialogue)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            
            if (state == NPCDialogueState.End)
            {
                DialogueManager.Instance.pendingScene = nextScene;
            }
                Interact();
            if (state == NPCDialogueState.Start)
            {
                state = NPCDialogueState.Mid;
                wall.SetActive(false);
            }
        }
    }

    void Interact()
    {
        string id = state switch
        {
            NPCDialogueState.Start => startId,
            NPCDialogueState.Mid => midId,
            NPCDialogueState.End => endId,
            _ => startId
        };

        var d = DialogueDatabase.Instance.Get(id);

        DialogueManager.Instance.StartDialogue(d);
    }

    public void changeToEnd()
    {
        state = NPCDialogueState.End;
    }

    private void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("Player"))
        {
            playerIn = true;
            orb.SetActive(true);
        }
            
    }

    private void OnTriggerExit2D(Collider2D c)
    {
        if (c.CompareTag("Player"))
        {
            playerIn = false;
            orb.SetActive(false);
        }
    }
}