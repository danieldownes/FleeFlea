using UnityEngine;
using System.Collections;
using UnityEngine.SocialPlatforms;
using UnityEngine.SocialPlatforms.GameCenter;

public class SocialHelper : MonoBehaviour
{	
    private static string LEADERBOARD_NAME = "LeaderboardScores";
    /*
    void Start ()
    {
        ILeaderboard leaderboard = Social.CreateLeaderboard();
        leaderboard.id = LEADERBOARD_NAME;
        leaderboard.LoadScores(result =>
        {
            Debug.Log("Received " + leaderboard.scores.Length + " scores");
            foreach (IScore score in leaderboard.scores)
                Debug.Log(score);
        });
    }
    */

    public static void ReportScore(long score)
    {
        Debug.Log("Reporting score " + score + " on leaderboard " + LEADERBOARD_NAME);
        Social.ReportScore(score, LEADERBOARD_NAME, success =>
        {
            Debug.Log(success ? "Reported score successfully" : "Failed to report score");
        });
    }

    public static void ShowLeaderboard()
    {
        GameCenterPlatform.ShowLeaderboardUI(LEADERBOARD_NAME, TimeScope.Week);
        Debug.Log("ShowLeaderboard");
    }
}
