using UnityEngine;
using System.Collections.Generic;
using System.Linq;

// Basic AI/Player data. Attach to each character prefab
public enum Role { Town, Mafia }

public class AIPlayer : MonoBehaviour
{
    public string playerName = "AI";
    public Role role = Role.Town;
    public bool isHuman = false;
    public bool isAlive = true;
    public bool markedForDeath = false;

    // suspicion score used for voting; increased when AI acts suspiciously
    public float suspicion = 0f;

    // Night action: mafia attempts to kill someone
    public void PerformNightAction(List<AIPlayer> allPlayers)
    {
        if (!isAlive) return;
        if (role == Role.Mafia)
        {
            // choose a random non-mafia alive target
            var candidates = allPlayers.Where(p => p.isAlive && p.role != Role.Mafia).ToList();
            if (candidates.Count == 0) return;
            var target = candidates[Random.Range(0, candidates.Count)];
            // Mark the target for death (player's camera/doors might block this in a more complex system)
            target.markedForDeath = true;
            // Slightly increase suspicion for mafia who act (optional)
        }
        // Town: no night kill
    }

    // Day vote: select who to vote for (simple heuristic)
    public AIPlayer ChooseVoteTarget(List<AIPlayer> allPlayers)
    {
        if (!isAlive) return null;
        // Avoid voting for self; pick the highest suspicion among alive players
        var target = allPlayers
            .Where(p => p.isAlive && p != this)
            .OrderByDescending(p => p.suspicion + Random.Range(0f, 1f)) // randomness
            .FirstOrDefault();

        return target;
    }

    public void Die()
    {
        isAlive = false;
        // hide the sprite/disable collider; user can add death animation here
        var rend = GetComponentInChildren<SpriteRenderer>();
        if (rend) rend.color = new Color(0.3f, 0.3f, 0.3f, 0.6f);
        // Additional death logic
    }
}
