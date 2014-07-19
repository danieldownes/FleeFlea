using UnityEngine;
using System.Collections;
using Holoville.HOTween;

public class LevelManager : MonoBehaviour
{
    float speed = 6;

    float tapeTime = 3;
    float tapeTimeLast;

    float bloodTime = 2;
    float bloodTimeU = 3;
    float bloodTimeLast;

    void Update()
    {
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

        // Pill?
    }

    void addObj(string type)
    {
        Transform temp = ((GameObject)Instantiate(Resources.Load(type))).transform;

        if (type == "Blood")
            temp.position = new Vector3(temp.position.x, temp.position.y + Random.Range(-2.5f, 0f), temp.position.z);
        
        if (type == "Tape")
            temp.localScale = new Vector3(1f, Random.Range(1f, 2.8f), 1f);

        TweenParms parms = new TweenParms();
        parms = new TweenParms();
        parms.Prop("position", new Vector3(-temp.position.x, temp.position.y, temp.position.z));
        parms.Ease(EaseType.Linear);
        //parms.OnComplete(backoff_oncomplete);
        HOTween.To(temp, speed, parms);
    }
}
