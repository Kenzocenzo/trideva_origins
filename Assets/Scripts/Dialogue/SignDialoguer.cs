using UnityEngine;
using UnityEngine.Events;

public class SignDialoguer : MonoBehaviour
{
    bool playerIn;
    public GameObject orb;
    public string id;
    public UnityEvent doSmth;
    void Start()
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

            var d = DialogueDatabase.Instance.Get(id);

            DialogueManager.Instance.StartDialogue(d);
            doSmth?.Invoke();
        }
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
