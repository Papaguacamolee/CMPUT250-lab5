using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static BarkSystem;

public class BarkSystem : MonoBehaviour
{
    public TextAsset BarkCSV;

    public static BarkSystem Instance { get; private set; }

    [System.Serializable]
    public class BarkEntry
    {
        public string Class;
        public string State;
        public string Dialogue;
    }

    [System.Serializable]
    public class BarkEntryList
    {
        public BarkEntry[] entries;
    }

    private List<BarkEntry> barkList = new List<BarkEntry>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        ParseDialogueText();
    }


    void ParseDialogueText()
    {
        string[] lines = BarkCSV.text.Split('\n');

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            string[] splitRow = lines[i].Split(',');

            if (splitRow.Length >= 1)
            {
                BarkEntry entry = new BarkEntry
                {
                    Class = splitRow[0].Trim(),
                    State = splitRow[1].Trim(),
                    Dialogue = string.Join(",", splitRow, 2, splitRow.Length - 2).Trim() // Joining rest of the splits
                };

                barkList.Add(entry);
            }
        }
    }

    public string[] GetDialogue(string npcClass, string playerState)
    {
        List<string> dialogues = new List<string>();

        foreach (BarkEntry entry in barkList)
        {
            if (entry.Class == npcClass && entry.State == playerState)
            {
                dialogues.Add(entry.Dialogue);
            }
        }

        return dialogues.ToArray();
    }
}
