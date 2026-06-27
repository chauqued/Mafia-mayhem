using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

// Attach to a GameObject (VotingSystem) and hook UI elements
public class VotingSystem : MonoBehaviour
{
    public Transform voteListParent; // UI container for vote buttons
    public Button voteButtonPrefab;  // prefab for each player in voting UI
    public Text resultsText;
    private List<AIPlayer> players;
    private Dictionary<AIPlayer, int> votes = new Dictionary<AIPlayer, int>();
    private AIPlayer playerVotedForByHuman = null;

    public void Setup(List<AIPlayer> allPlayers)
    {
        players = allPlayers;
        votes.Clear();
        foreach (Transform t in voteListParent) Destroy(t.gameObject);

        foreach (var p in players)
        {
            if (!p.isAlive) continue;
            var btn = Instantiate(voteButtonPrefab, voteListParent);
            btn.GetComponentInChildren<Text>().text = p.playerName + (p.isHuman ? " (You)" : "");
            var captured = p;
            btn.onClick.AddListener(() => { OnHumanVote(captured); });
        }
        if (resultsText) resultsText.text = "Vote now.";
    }

    void OnHumanVote(AIPlayer target)
    {
        playerVotedForByHuman = target;
        if (resultsText) resultsText.text = "You voted for " + target.playerName;
    }

    public void StartVoting()
    {
        votes.Clear();
        foreach (var p in players) if (p.isAlive) votes[p] = 0;
        // AI choose their votes immediately
        foreach (var ai in players.Where(x => x.isAlive && !x.isHuman))
        {
            var target = ai.ChooseVoteTarget(players);
            if (target != null && votes.ContainsKey(target))
            {
                votes[target]++;
            }
        }
    }

    public void FinishVoting()
    {
        if (playerVotedForByHuman != null && playerVotedForByHuman.isAlive)
        {
            votes[playerVotedForByHuman]++;
        }
        // Tally
        var ordered = votes.OrderByDescending(kv => kv.Value).ToList();
        string s = "Votes:\n";
        foreach (var kv in ordered) s += $"{kv.Key.playerName}: {kv.Value}\n";
        if (resultsText) resultsText.text = s;
    }

    public AIPlayer GetLynchTarget()
    {
        if (votes.Count == 0) return null;
        var max = votes.Max(kv => kv.Value);
        var top = votes.Where(kv => kv.Value == max).Select(kv => kv.Key).ToList();
        // tie-breaker
        return top[Random.Range(0, top.Count)];
    }
}
