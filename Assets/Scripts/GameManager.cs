using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

// Attach to an empty GameObject named GameManager
public class GameManager : MonoBehaviour
{
    public float nightDuration = 60f;
    public float dayDuration = 30f;
    public List<AIPlayer> players = new List<AIPlayer>(); // include player (human) as one of them
    public CameraController cameraController;
    public PowerSystem powerSystem;
    public VotingSystem votingSystem;
    public GameObject nightHUD;
    public GameObject dayHUD;
    public GameObject jumpScarePanel;

    private int nightCount = 0;

    void Start()
    {
        StartCoroutine(GameLoop());
    }

    IEnumerator GameLoop()
    {
        while (true)
        {
            nightCount++;
            // Start Night
            nightHUD.SetActive(true);
            dayHUD.SetActive(false);
            cameraController.EnableControl(true);
            votingSystem.gameObject.SetActive(false);

            yield return StartCoroutine(NightPhase());

            // Resolve deaths recorded during night
            ResolveNightDeaths();

            // Check win conditions
            if (CheckWin()) yield break;

            // Start Day
            cameraController.EnableControl(false);
            nightHUD.SetActive(false);
            dayHUD.SetActive(true);
            votingSystem.gameObject.SetActive(true);
            votingSystem.Setup(players);

            yield return StartCoroutine(DayPhase());

            ResolveDayVotes();

            if (CheckWin()) yield break;
        }
    }

    IEnumerator NightPhase()
    {
        float timer = nightDuration;
        while (timer > 0f)
        {
            // Let camera and power system run; AI pick night actions early on
            foreach (var p in players)
            {
                if (p.isAlive && !p.isHuman)
                    p.PerformNightAction(players);
            }
            timer -= Time.deltaTime;
            yield return null;
        }
    }

    void ResolveNightDeaths()
    {
        // Each player may have been targeted; we process kills now.
        foreach (var p in players.ToList())
        {
            if (!p.isAlive) continue;
            if (p.markedForDeath)
            {
                // If player is the human, show jump scare
                if (p.isHuman)
                {
                    StartCoroutine(ShowJumpScare(p));
                    p.Die();
                    // End game or respawn logic could be here
                }
                else
                {
                    p.Die();
                }
            }
            p.markedForDeath = false;
        }
    }

    IEnumerator ShowJumpScare(AIPlayer victim)
    {
        if (jumpScarePanel) {
            jumpScarePanel.SetActive(true);
            yield return new WaitForSeconds(2f);
            jumpScarePanel.SetActive(false);
        } else {
            yield return null;
        }
    }

    IEnumerator DayPhase()
    {
        float timer = dayDuration;
        // Give AI time to compute votes, let player vote
        votingSystem.StartVoting();
        while (timer > 0f)
        {
            // AI may change votes as needed (not implemented complexly here)
            timer -= Time.deltaTime;
            yield return null;
        }
        votingSystem.FinishVoting();
    }

    void ResolveDayVotes()
    {
        var lynched = votingSystem.GetLynchTarget();
        if (lynched != null)
        {
            lynched.Die();
            Debug.Log("Lynched: " + lynched.playerName);
        }
    }

    bool CheckWin()
    {
        int mafia = players.Count(p => p.isAlive && p.role == Role.Mafia);
        int town = players.Count(p => p.isAlive && p.role != Role.Mafia);
        if (mafia == 0)
        {
            Debug.Log("Town has won!");
            // display UI, stop game loop
            StopAllCoroutines();
            return true;
        }
        if (mafia >= town)
        {
            Debug.Log("Mafia has won!");
            StopAllCoroutines();
            return true;
        }
        return false;
    }
}
