using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelRestart : MonoBehaviour
{
    [SerializeField] private PlayerRestartVote playerPast;
    [SerializeField] private PlayerRestartVote playerFuture;

    private bool isRestarting;

    private void OnEnable()
    {
        playerPast.VoteChanged += CheckVotes;
        playerFuture.VoteChanged += CheckVotes;
    }

    private void OnDisable()
    {
        playerPast.VoteChanged -= CheckVotes;
        playerFuture.VoteChanged -= CheckVotes;
    }

    private void CheckVotes()
    {
        if (isRestarting)
            return;

        if (playerPast.RestartRequested &&
            playerFuture.RestartRequested)
        {
            RestartLevel();
        }
    }

    private void RestartLevel()
    {
        isRestarting = true;
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}