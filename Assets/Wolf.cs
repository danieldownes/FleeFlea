using UnityEngine;
using System.Collections;
using Holoville.HOTween;

public class Wolf : MonoBehaviour
{
    public GameControl game;

    public bool waiting;    // Waiting for jumping flea to fall

    float direction;
    public float apexTime;
    
    Vector3 startpos;
    Vector3 endpos;

	void Start ()
    {
        HOTween.Init(false, false, true);
        HOTween.EnableOverwriteManager();

        startpos = transform.position;
        endpos = new Vector3(-0.14f, startpos.y, 0);
	}

    public void reset()
    {
        waiting = false;
        direction = 0;
        HOTween.Kill(this.transform);
        transform.position = startpos;
        this.GetComponent<tk2dSpriteAnimator>().Play("Run");
    }

    public void advance()
    {
        advance(1);
    }
    public void advance(float speed)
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
        HOTween.To(this.transform, apexTime * (transform.position.x / startpos.x) * speed, parms);
    }

    void advance_oncomplete()
    {
        Debug.Log("advance_oncomplete");
        
        waiting = true;

    }

    // Flea caught on tape, just show wolf running off screen
    public void offscreen() 
    {
        TweenParms parms = new TweenParms();
        parms = new TweenParms();
        Vector3 offPos = new Vector3(startpos.x + 7f, startpos.y, startpos.z);
        parms.Prop("position", offPos);
        parms.Ease(EaseType.Linear);
        parms.OnComplete(advance_oncomplete);
        HOTween.To(this.transform, 3f, parms);
    }

    void offscreen_oncomplete()
    {
        // Game over
    }

    public void backoff()
    {
        backoff(1);
    }

    public void backoff(float speed)
    {
        if (direction == -1)
            return;
        direction = -1;

        waiting = false;

        TweenParms parms = new TweenParms();
        parms = new TweenParms();
        parms.Prop("position", startpos);
        parms.Ease(EaseType.Linear);
        parms.OnComplete(backoff_oncomplete);
        float tt = 1 - (-transform.position.x / -startpos.x);
        Debug.Log("tt=" + tt.ToString());
        HOTween.To(this.transform, apexTime * tt * speed, parms);
    }

    void backoff_oncomplete()
    {
        //Debug.Log("backoff_oncomplete");
        direction = 0;
    }


    

}
