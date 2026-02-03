using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NPC : AnimatedEntity
{
    [SerializeField] TextMeshPro dialogue;
    [SerializeField] string npcClass;
    string gameState;

    void Start()
    {
        AnimationSetup();
    }
    void Update()
    {
        AnimationUpdate();
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            gameState = other.GetComponent<Player>().GetGameState();
            string[] lines = BarkSystem.Instance.GetDialogue(npcClass, gameState);

            if(lines.Length > 0)
            {
                string line = lines[Random.Range(0, lines.Length)].ToString();

                // Removing the " ", if there is any
                if (line.StartsWith("\"") && line.EndsWith("\""))
                {
                    line = line.Substring(1, line.Length - 2);
                }

                dialogue.text = line;
            }
            else
            {
                Debug.Log("Class or State not Found!");
            }
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if(other.tag == "Player")
        {
            dialogue.text = "";
        }
        
    }
}
