using UnityEngine;
using System.Collections;
using Holoville.HOTween;

public class LevelManager : MonoBehaviour
{
    public GameControl game;

    float speed = 6;

    float xTweenAmount = -6.4f;

    float tapeTime = 3;
    float tapeTimeLast;

    float bloodTime = 2;
    float bloodTimeU = 3;
    float bloodTimeLast;

    float chilliTime = 6.6f;
    float chilliTimeU = 3;
    float chilliTimeLast;
    
    float socketTime = 12;
    float socketTimeLast;

    float wallTime = 0.6f;
    float wallTimeLast;
    bool wallpaperFlip;

    void Start()
    {
        socketTimeLast = -socketTime;
        wallTimeLast = -wallTime;

        // Spawn required objects
    }

    public void resetBg()
    {
        //GameObject[] background = GameObject.FindGameObjectsWithTag("background");
        //this.findf

        foreach (Transform child in transform)
        {
            GameObject.Destroy(child.gameObject);
        }

        for (float o = 0.643f; o < -xTweenAmount; o = o + 0.643f)
        {
            addObj("Wallpaper", o);
        }
    }

    public void startLevel()
    {
        Time.timeScale = 1;

        bloodTimeLast = Time.time + 1f;
        tapeTimeLast = Time.time + 1f;
        chilliTimeLast = Time.time + 1f;
    }

    void Update()
    {
        if (!game.isMoving)
            return;

        if (wallTimeLast + wallTime < Time.time)
        {
            addObj("Wallpaper", 0);
            wallTimeLast = Time.time;
        }

        if (socketTimeLast + socketTime < Time.time)
        {
            addObj("Socket", 0);
            socketTimeLast = Time.time;
        }


        if (game.isGameOver)
            return;

        // Tape
        if (tapeTimeLast + tapeTime < Time.time)
        {
            addObj("Tape", 0);
            tapeTimeLast = Time.time;
        }

        // Blood
        if (bloodTimeLast + bloodTime < Time.time)
        {
            addObj("Blood", 0);
            bloodTimeLast = Time.time;
        }

        // Chilli
        if (chilliTimeLast + chilliTime < Time.time)
        {
            addObj("Chilli", 0);
            chilliTimeLast = Time.time;
        }

    }

    void addObj(string type, float xOffset)
    {
        Transform temp = ((GameObject)Instantiate(Resources.Load(type))).transform;

        temp.parent = this.transform;

        if (type == "Blood" || type == "Chilli")
            temp.position += Vector3.up * Random.Range(-2.5f, 0f);
        
        if (type == "Tape")
            temp.localScale = new Vector3(1f, Random.Range(1f, 2.8f), 1f);

        if (type == "Wallpaper" && (wallpaperFlip = !wallpaperFlip))
            temp.localScale = new Vector3(1f, -1f, 1f);

        temp.position += Vector3.left * xOffset;

        TweenParms parms = new TweenParms();
        parms = new TweenParms();
        parms.Prop("position", new Vector3(temp.position.x + xTweenAmount, temp.position.y, temp.position.z));
        parms.Ease(EaseType.Linear);
        parms.OnComplete(obj_oncomplete, temp.gameObject);
        parms.AutoKill(true);
        HOTween.To(temp, speed, parms);
    }

    void obj_oncomplete(TweenEvent data)
    {
        GameObject.Destroy((GameObject)data.parms[0]); 
    }
}
