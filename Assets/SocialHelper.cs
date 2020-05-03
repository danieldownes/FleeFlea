using UnityEngine;
using System.Collections;
using UnityEngine.SocialPlatforms;
using UnityEngine.SocialPlatforms.GameCenter;

public class SocialHelper : MonoBehaviour
{
    private static string LEADERBOARD_NAME = "LeaderboardScores";

    void Start()
    {
        // Authenticate and register a ProcessAuthentication callback
        // This call needs to be made before we can proceed to other calls in the Social API
#if UNITY_IPHONE || UNITY_ANDROID
        Social.localUser.Authenticate( ProcessAuthentication );
#endif
    }

    // This function gets called when Authenticate completes
    // Note that if the operation is successful, Social.localUser will contain data from the server. 
    void ProcessAuthentication(bool success)
    {
        if (success)
        {
            Debug.Log("Authenticated");

            // Request loaded achievements, and register a callback for processing them
            //Social.LoadAchievements(ProcessLoadedAchievements);
        }
        else
            Debug.Log("Failed to authenticate");
    }

    public static void ReportScore(long score)
    {
        Debug.Log("Reporting score " + score + " on leaderboard " + LEADERBOARD_NAME);

#if UNITY_IPHONE || UNITY_ANDROID
        if (!Social.localUser.authenticated)
        {
            Debug.Log("Social.localUser NOT authenticated");
            return;
        }else
            Debug.Log("Social.localUser authenticated");

        Social.ReportScore(score, LEADERBOARD_NAME, success =>
        {
            Debug.Log(success ? "Reported score successfully" : "Failed to report score");
        });
#endif
    }

    public static void ShowLeaderboard()
    {
#if UNITY_IPHONE || UNITY_ANDROID
        GameCenterPlatform.ShowLeaderboardUI(LEADERBOARD_NAME, TimeScope.Week);
#endif
        Debug.Log("ShowLeaderboard");
    }
}
