using UnityEngine;
using System.Collections;
using Holoville.HOTween;

public class Flea : MonoBehaviour
{
    public GameControl game;
    public Wolf wolf;

    public tk2dSprite tkSprite;
    public tk2dSpriteAnimator tkAni;

    //public bool buttonDown;

    Tweener fleaTween;

    float direction; // 0 = running, 1 = Jumping, -1 = falling
    float apexTime = 2f;
    float maxHeight = 3.5f;
    Vector3 startpos;
    Vector3 endpos;

    public float bloodPoints = 0.27f;

    float chilliCountdown;   // > 0 == Chilli active
    static float CHILLI_TIME = 4f;

    float fatCountdown;
    static float FAT_TIME = 5f;

	void Start ()
    {
        HOTween.Init(false, false, true);
        HOTween.EnableOverwriteManager();

        tkSprite = (tk2dSprite)this.GetComponent<tk2dSprite>();
        tkAni = (tk2dSpriteAnimator)this.GetComponent<tk2dSpriteAnimator>();

        startpos = transform.position;
        endpos = new Vector3(startpos.x, startpos.y + maxHeight, startpos.z);
	}

    public void reset()
    {
        transform.position = startpos;
        transform.localScale = Vector3.one;
        direction = 0;
        chilliCountdown = 0;
        fatCountdown = 0;
        GetComponent<Trail>().emit = false;
        tkAni.Play("Run");
    }
	
	void Update()
    {
        if (game.isGameOver)
            return;

        if( Input.GetKeyDown(KeyCode.Space))
            buttonDown();

        // If release before reaching maximus, then change direction quicker
        if (Input.GetKeyUp(KeyCode.Space))
            buttonUp();

        // If Chilli is active, then control countdown
        if (chilliCountdown > 0)
        {
            chilliCountdown -= Time.deltaTime;

            // Finished countdown?
            if (chilliCountdown <= 0)
            {
                Time.timeScale = 1;
                GetComponent<Trail>().emit = false;
                tkAni.Play("Run");
                game.playClip(8);
            }
        }

        // If Fat-pill is active, then control countdown
        if (fatCountdown > 0)
        {
            fatCountdown -= Time.deltaTime;

            // Finished countdown?
            if (fatCountdown <= 0)
            {
                transform.localScale = Vector3.one;
                game.playClip(9);
            }
        }

	}

    public void buttonDown()
    {
        if (game.isGameOver)
            return;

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
            parms.AutoKill(false);
            fleaTween = HOTween.To(this.transform, apexTime, parms);

            tkAni.Play("Jump");

            if(chilliCountdown <= 0)    // Only advance wolf if chilli not active
                wolf.advance();
        }
            
        // Falling, then slow down
        if (direction == -1)
            drop(1.5f);
    }

    public void buttonUp()
    {
        if (game.isGameOver)
            return;

        up_oncomplete();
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
        parms.AutoKill(false);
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

        if( wolf.waiting)
            game.wolfCaughtFlea();
        else
            wolf.backoff();
    }

    void HitCompleteDelegate(tk2dSpriteAnimator sprite, tk2dSpriteAnimationClip clip)
    {
        tkAni.AnimationCompleted = null;
        if (!game.isGameOver && direction == 0)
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

            GetComponent<Trail>().emit = false;
            GetComponent<Trail>().enabled = false;

            tkAni.Play("Stuck");

            game.playClip(7);   // Stuck on tape sound

            return;
        }

        else if (col.gameObject.name == "Blood(Clone)")
        {
            game.updateBlood(bloodPoints);
        }

        else if (col.gameObject.name == "Chilli(Clone)")
        {
            game.playClip(3);   // Chilli sound

            // Chilli trail effect
            GetComponent<Trail>().enabled = true;
            GetComponent<Trail>().emit = true;

            Time.timeScale = 1.7f;
            wolf.backoff(0.5f);
            wolf.GetComponent<tk2dSpriteAnimator>().Play("RunSlow");

            chilliCountdown = CHILLI_TIME;
        }

        else if (col.gameObject.name == "Fatpill(Clone)")
        {
            game.playClip(4);
            transform.localScale = Vector3.one * 1.6f;
            fatCountdown = FAT_TIME;
        }

        GameObject.Destroy(col.gameObject);
    }

    public void dieByWolf()
    {
        GetComponent<Trail>().emit = false;
        GetComponent<Trail>().enabled = false;
        tkAni.Play("DieByWolf");
    }
}
