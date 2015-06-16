using UnityEngine;
using System.Collections;
using Holoville.HOTween;

public class LevelManager : MonoBehaviour
{
    // Controls the spawning of level and bg elements


    public GameControl game;

    public bool bWideScreen;
    
    float speed = 6;

    float xStartOffset = 0;
    float xTweenAmount = -6.4f;

    float tapeTime;
    float tapeTimeLast;
    float tapeLength;

    float bloodTime = 2;
    //float bloodTimeU = 3;
    float bloodTimeLast;

    float chilliTime;
    //float chilliTimeU = 3;
    float chilliTimeLast;
    
    float socketTime = 12;
    float socketTimeLast;

    float frameTime = 15f;
    float frameTimeLast;
	int frameN;
	static int FRAMES = 4;

    float wallTime = 0.6f;
    float wallTimeLast;
    bool wallpaperFlip;

    float fatTime;
    float fatTimeLast;

    void Start()
    {
        socketTimeLast = -socketTime;
        wallTimeLast = -wallTime;

        if (Camera.main.aspect >= 1.7)
        {
            bWideScreen = true;
            xStartOffset = 0.8f;
            xTweenAmount -= xStartOffset;
        }

        // Spawn required objects
    }

    public void startLevel()
    {
        Time.timeScale = 1;

        bloodTimeLast = Time.time + 1f;
        tapeTimeLast = Time.time + 1f;
        chilliTimeLast = Time.time + 1f;
        fatTimeLast = Time.time + 1f;
        frameTimeLast = Time.time + 1f;
    
        // Reset difficulty varibles
        game.wolf.apexTime = 20f;
        game.flea.bloodPoints = 0.27f;
        game.bloodBank.bloodDecreseSpeed = -0.005f;
        fatTime = 16f;
        chilliTime = 6.6f;
        tapeLength = 1.5f;
        tapeTime = 7;
    }

    public void nextLevel()
    {
        // Wolf speed
        if( game.wolf.apexTime > 5)
            game.wolf.apexTime -= 1f;

        // Blood needed (amount per drop)
        game.flea.bloodPoints *= 0.7f;

        // Blood drain speed
        //if (game.bloodBank.bloodDecreseSpeed > -0.1f) 
        game.bloodBank.bloodDecreseSpeed *= 0.7f;

        // Number of fat pills
        if( fatTime > 4)
            fatTime -= 0.5f;

	    // Number of Chilli
        chilliTime *= 1.1f;

	    // Length of tape
        if (tapeLength < 3)
            tapeLength += 0.3f;

	    // Number of tape
        if( tapeTime > 2.5f)
            tapeTime -= 1f;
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

        if (frameTimeLast + frameTime < Time.time)
        {
			frameN++;
			if( frameN > FRAMES)
				frameN = 1;

            addObj("Frame" + frameN.ToString(), 0);
            frameTimeLast = Time.time;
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

        // Fat Pill
        if (fatTimeLast + fatTime < Time.time)
        {
            addObj("Fatpill", 0);
            fatTimeLast = Time.time;
        }

    }

    void addObj(string type, float xOffset)
    {
        Transform temp = ((GameObject)Instantiate(Resources.Load(type))).transform;

        temp.parent = this.transform;

        if (type == "Blood" || type == "Chilli" || type == "Fatpill")
            temp.position += Vector3.up * Random.Range(-2.5f, 0f);
        
        if (type == "Tape")
            temp.localScale = new Vector3(1f, Random.Range(1f, tapeLength), 1f);

        if (type == "Wallpaper" && (wallpaperFlip = !wallpaperFlip))
            temp.localScale = new Vector3(1f, -1f, 1f);

        temp.position += Vector3.left * (xOffset - xStartOffset);

        TweenParms parms = new TweenParms();
        parms = new TweenParms();
        parms.Prop("position", new Vector3(temp.position.x + xTweenAmount - xStartOffset, temp.position.y, temp.position.z));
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
