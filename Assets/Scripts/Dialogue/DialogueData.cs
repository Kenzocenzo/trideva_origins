using System;

[Serializable]
public class DialogueDatabaseWrapper
{
    public DialogueData[] dialogues;
}

[Serializable]
public class DialogueData
{
    public string id;

    public string type; // npc / sign / cutscene

    public bool showPortrait = true;
    public bool showName = true;

    public DialogueLine[] lines;
}

[Serializable]
public class DialogueLine
{
    public string speaker;      // "Micha³"
    public string portrait;     // happy / angry / love
    public string text;

    public string fullscreenImage;
}