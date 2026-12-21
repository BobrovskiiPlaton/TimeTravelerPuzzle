using UnityEngine;
using System;

public class PlayerRestartVote : MonoBehaviour
{
    [SerializeField] private bool restartRequested;

    public bool RestartRequested => restartRequested;

    public event Action VoteChanged;

    public void ToggleVote()
    {
        restartRequested = !restartRequested;
        VoteChanged?.Invoke();
    }
}