using UnityEngine;
using System.Collections;
using Holoville.HOTween;

public class FleaJump : MonoBehaviour
{
    public GameControl game;
    public Wolf wolf;

    public tk2dSpriteAnimator tkAni;

    float direction;
    float apexTime = 2f;
    float maxHeight = 3.5f;
    Vector3 startpos;
    Vector3 endpos;

	void Start ()
    {
        HOTween.Init(false, false, true);
        HOTween.EnableOverwriteManager();

        tkAni = (tk2dSpriteAnimator)this.GetComponent<tk2dSpriteAnimator>();

        startpos = transform.position;
        endpos = new Vector3(startpos.x, startpos.y + maxHeight, startpos.z);
	}
	
	void Update()
    {
        if( Input.GetKeyDown(KeyCode.Space))
        {
            // Start jump
            if (direction == 0)
                direction = 1;

            // Continue upwards accelleration
            if (direction == 1)
            {
                TweenParms parms = new TweenParms();
                parms = new TweenParms();
                parms.Prop("position", endpos);
                parms.Ease(EaseType.EaseOutSine); //EaseOutCirc
                parms.OnComplete(up_oncomplete);
                HOTween.To(this.transform, apexTime, parms);

                tkAni.Play("Jump");

                wolf.advance();
            }
            
            // Falling, then slow down
            if (direction == -1)
                drop(1.5f);
        }


        // If release before reaching maximus, then change direction quicker
        if (Input.GetKeyUp(KeyCode.Space))
        {
            up_oncomplete();
        }
	}

    void up_oncomplete()
    {
        //Debug.Log("up_oncomplete");
        direction = -1;

        drop(1);
    }

    
    void drop(float speed)
    {
        TweenParms parms = new TweenParms();
        parms = new TweenParms();
        parms.Prop("position", startpos);
        parms.Ease(EaseType.EaseInSine);
        parms.OnComplete(down_oncomplete);
        HOTween.To(this.transform, apexTime * ((this.gameObject.transform.position.y - startpos.y) / maxHeight) * speed, parms);

        tkAni.Play("Fall");
    }

    void down_oncomplete()
    {
        if (direction != -1)
            return;

        //Debug.Log("down_oncomplete");
        direction = 0;

        tkAni.Play("Land");
        tkAni.AnimationCompleted = HitCompleteDelegate;

        wolf.backoff();
    }

    void HitCompleteDelegate(tk2dSpriteAnimator sprite, tk2dSpriteAnimationClip clip)
    {
        tkAni.AnimationCompleted = null;
        tkAni.Play("Run");
    }


    void OnTriggerEnter(Collider col)
    {
        Debug.Log("Collide=" + col.gameObject.name);

        if (col.gameObject.name == "Blood(Clone)")
            game.updateBlood(0.1f);

        GameObject.Destroy(col.gameObject);
    }
}
