using UnityEngine;
using System.Collections;

public class GameOverScreen : MonoBehaviour
{
    public tk2dTextMesh txtScore;
    public tk2dTextMesh txtBest;


    public bool setScore(int newScore)
    {
        bool newBestScore = true;
        int bestScore = newScore;
        
        // Check saved best score, and save new score if better
        if (PlayerPrefs.HasKey("BEST_SCORE"))
        {
            if (PlayerPrefs.GetInt("BEST_SCORE") < newScore)
            {
                PlayerPrefs.SetInt("BEST_SCORE", newScore);
            }
            else
            {
                bestScore = PlayerPrefs.GetInt("BEST_SCORE");
                newBestScore = false;
            }
        }
        else
            PlayerPrefs.SetInt("BEST_SCORE", newScore);

        // Set lables
        txtScore.text = "SCORE: " + newScore.ToString();
        txtBest.text = "BEST: " + bestScore.ToString();

        SocialHelper.ReportScore((long)newScore);

        return newBestScore;
    }
}
