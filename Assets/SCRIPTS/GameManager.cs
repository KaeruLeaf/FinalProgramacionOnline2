using Fusion;
using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : NetworkBehaviour
{
    public static GameManager instance;

    public event Action<PlayerRef, int> OnScoreUpdated;

    private Dictionary<PlayerRef, int> scores = new Dictionary<PlayerRef, int>();

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public void AddScore(PlayerRef player, int amount)
    {
        if (!Runner.IsServer) return;

        if (!scores.ContainsKey(player))
            scores[player] = 0;

        scores[player] += amount;

        OnScoreUpdated?.Invoke(player, scores[player]);


        RpcUpdateScore(player, scores[player]);
    }


    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RpcUpdateScore(PlayerRef player, int newScore)
    {
        OnScoreUpdated?.Invoke(player, newScore);
    }

    public int GetScore(PlayerRef player)
    {
        return scores.ContainsKey(player) ? scores[player] : 0;
    }

    public void ResetScores()
    {
        if (!Runner.IsServer) return;
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        List<PlayerRef> allPlayers = new List<PlayerRef>(scores.Keys);

        foreach (var player in allPlayers)
        {
            scores[player] = 0;
            RpcUpdateScore(player, 0);
        }
        OnScoreUpdated?.Invoke(default, 0);
    }

    [SerializeField] private GameObject endScreen;
    public void ShowGameOver()
    {
        endScreen.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
