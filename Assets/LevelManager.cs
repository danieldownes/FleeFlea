using UnityEngine;
using System.Collections;
using Holoville.HOTween;

public class LevelManager : MonoBehaviour
{
    public GameControl game;

    float speed = 6;

    float tweenTo = -3.2f;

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
    }

    public void startLevel()
    {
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
            addObj("Wallpaper");
            wallTimeLast = Time.time;
        }

        if (socketTimeLast + socketTime < Time.time)
        {
            addObj("Socket");
            socketTimeLast = Time.time;
        }


        if (game.isGameOver)
            return;

        // Tape
        if (tapeTimeLast + tapeTime < Time.time)
        {
            addObj("Tape");
            tapeTimeLast = Time.time;
        }

        // Blood
        if (bloodTimeLast + bloodTime < Time.time)
        {
            addObj("Blood");
            bloodTimeLast = Time.time;
        }

        // Chilli
        if (chilliTimeLast + chilliTime < Time.time)
        {
            addObj("Chilli");
            chilliTimeLast = Time.time;
        }

    }

    void addObj(string type)
    {
        Transform temp = ((GameObject)Instantiate(Resources.Load(type))).transform;

        if (type == "Blood" || type == "Chilli")
            temp.position = new Vector3(temp.position.x, temp.position.y + Random.Range(-2.5f, 0f), temp.position.z);
        
        if (type == "Tape")
            temp.localScale = new Vector3(1f, Random.Range(1f, 2.8f), 1f);

        if (type == "Wallpaper" && (wallpaperFlip = !wallpaperFlip))
            temp.localScale = new Vector3(1f, -1f, 1f);

        TweenParms parms = new TweenParms();
        parms = new TweenParms();
        parms.Prop("position", new Vector3(tweenTo, temp.position.y, temp.position.z));
        parms.Ease(EaseType.Linear);
        //parms.OnComplete(backoff_oncomplete);
        HOTween.To(temp, speed, parms);
    }
}
