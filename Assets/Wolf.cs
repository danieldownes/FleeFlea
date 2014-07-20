using UnityEngine;
using System.Collections;
using Holoville.HOTween;

public class Wolf : MonoBehaviour
{
    float direction;
    float apexTime = 20f;
    
    Vector3 startpos;
    Vector3 endpos;

	void Start ()
    {
        HOTween.Init(false, false, true);
        HOTween.EnableOverwriteManager();

        startpos = transform.position;
        endpos = new Vector3(0, startpos.y, 0);

        advance();
	}

    public void advance()
    {
        // Move forward
        if (direction == 1)
            return;

        direction = 1;
        
        TweenParms parms = new TweenParms();
        parms = new TweenParms();
        parms.Prop("position", endpos);
        parms.Ease(EaseType.Linear);
        parms.OnComplete(advance_oncomplete);
        HOTween.To(this.transform, apexTime * (transform.position.x / startpos.x), parms);
    }

    void advance_oncomplete()
    {
        //Debug.Log("advance_oncomplete");
        // Game over
    }

    public void backoff()
    {
        if (direction == -1)
            return;
        direction = -1;

        TweenParms parms = new TweenParms();
        parms = new TweenParms();
        parms.Prop("position", startpos);
        parms.Ease(EaseType.Linear);
        parms.OnComplete(backoff_oncomplete);
        float tt = 1 - (-transform.position.x / -startpos.x);
        Debug.Log("tt=" + tt.ToString());
        HOTween.To(this.transform, apexTime * tt, parms);
    }

    void backoff_oncomplete()
    {
        //Debug.Log("backoff_oncomplete");
        direction = 0;
    }


    

}
