using UnityEngine;
using System.Collections;

public class GameOverScreen : MonoBehaviour
{
    public tk2dTextMesh txtScore;
    public tk2dTextMesh txtBest;


    void Start()
    {
        // TODO: Load best score
    }


    public void setScore(int newScore)
    {
        txtScore.text = newScore.ToString();
        txtBest.text = newScore.ToString();

        // TODO: Check saved best score
    }
}
