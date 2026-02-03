using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Flag : MonoBehaviour
{
    Player player;
    public GameObject flag;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            player = other.GetComponent<Player>();
            // Change the Player state and make the flag invisible
            player.SetGameState("Flag");
            flag.SetActive(false);
        }
    }

    // Sets a State
    void SetPlayerState(string state)
    {
        player.SetGameState(state);     
    }


    // Gets a State
    string GetPlayerState()
    {        
        return player.GetGameState();
    }

    
}
