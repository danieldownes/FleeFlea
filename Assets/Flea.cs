using UnityEngine;
using System.Collections;
using Holoville.HOTween;

public class Flea : MonoBehaviour
{
    public GameControl game;
    public Wolf wolf;

    public tk2dSpriteAnimator tkAni;

    Tweener fleaTween;

    float direction;
    float apexTime = 2f;
    float maxHeight = 3.5f;
    Vector3 startpos;
    Vector3 endpos;

    float chilliCountdown;
    static float CHILLI_TIME = 4f;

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
        if (game.isGameOver)
            return;

        if( Input.GetKeyDown(KeyCode.Space))
        {
            // Start jump
            if (direction == 0)
            {
                direction = 1;
                game.playClip(0);   // Jump sound
            }

            // Continue upwards accelleration
            if (direction == 1)
            {
                TweenParms parms = new TweenParms();
                parms = new TweenParms();
                parms.Prop("position", endpos);
                parms.Ease(EaseType.EaseOutSine); //EaseOutCirc
                parms.OnComplete(up_oncomplete);
                fleaTween = HOTween.To(this.transform, apexTime, parms);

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

        // If Chilli is active, then control countdown
        if (chilliCountdown > 0)
        {
            chilliCountdown -= Time.deltaTime;

            // Finished countdown?
            if (chilliCountdown <= 0)
            {
                Time.timeScale = 1;
                GetComponent<Trail>().emit = false;
                wolf.GetComponent<tk2dSpriteAnimator>().Play("Run");
            }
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
        fleaTween = HOTween.To(this.transform, apexTime * ((this.gameObject.transform.position.y - startpos.y) / maxHeight) * speed, parms);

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

        game.playClip(1); // Land sound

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

        if (col.gameObject.name == "Tape(Clone)")
        {
            transform.position = new Vector3( col.transform.position.x, transform.position.y, transform.position.x);

            game.gameOver();
            wolf.offscreen();

            return;
        }

        if (col.gameObject.name == "Blood(Clone)")
        {
            game.updateBlood(0.1f);
            game.playClip(2);   // Blood-collect sound
        }

        if (col.gameObject.name == "Chilli(Clone)")
        {
            game.playClip(3);   // Chilli sound

            // Chilli trail effect
            GetComponent<Trail>().emit = true;

            Time.timeScale = 1.7f;
            wolf.backoff(0.5f);
            wolf.GetComponent<tk2dSpriteAnimator>().Play("RunSlow");

            chilliCountdown = CHILLI_TIME;
        }

        GameObject.Destroy(col.gameObject);
    }
}
