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

    //Tweener fleaTween;

    float direction; // 0 = running, 1 = Jumping, -1 = falling
    float apexTime = 2f;
    float maxHeight = 3.5f;
    Vector3 startpos;
    Vector3 endpos;

    public float bloodPoints;

    float chilliCountdown;   // > 0 == Chilli active
    static float CHILLI_TIME = 4f;

    float fatCountdown;
    static float FAT_TIME = 5f;

    int statJumps;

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

        statJumps = 0;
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
                wolf.GetComponent<tk2dSpriteAnimator>().Play("Run");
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
                Time.timeScale = 1f;
                transform.localScale = Vector3.one;
                wolf.GetComponent<tk2dSpriteAnimator>().Play("Run");
                game.playClip(9);
            }
        }

	}

    public void buttonDown()
    {
        if (game.isGameOver)
            return;

        // Remove 'Tap & Hold' message
        if (statJumps == 0)
            game.screenMenu.hideTap();

        // Start jump
        if (direction == 0)
        {
            direction = 1;
            game.playClip(0);   // Jump sound
            statJumps++;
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
            //fleaTween = 
            HOTween.To(this.transform, apexTime, parms);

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
        //fleaTween = 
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

        game.playClip(1); // Land sound

        if( wolf.waiting)
            game.wolfCaughtFlea();
        else if( fatCountdown <= 0) // Only backoff wolf if not fat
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
            Debug.Log("BLOOD:" + bloodPoints.ToString());
            game.bloodBank.updateBlood(bloodPoints, true);
            col.gameObject.GetComponent<Rigidbody>().detectCollisions = false;

            TweenParms parms = new TweenParms();
            parms = new TweenParms();
            parms.Prop("position", game.bloodBank.transform.position);
            parms.Ease(EaseType.EaseInExpo);
            parms.OnComplete(obj_oncomplete, col.gameObject);
            HOTween.To(col.transform, 0.4f, parms);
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

            // Cancel fat-pill
            transform.localScale = Vector3.one;
            fatCountdown = 0;
        }

        else if (col.gameObject.name == "Fatpill(Clone)")
        {
            game.playClip(4);
            
            // Tween to scale fat
            TweenParms parms = new TweenParms();
            parms = new TweenParms();
            parms.Prop("localScale", Vector3.one * 1.6f);
            parms.Ease(EaseType.EaseOutBounce);
            HOTween.To(transform, 0.5f, parms);

            drop(0.5f);

            Time.timeScale = 0.7f;
            wolf.advance(0.5f);
            wolf.GetComponent<tk2dSpriteAnimator>().Play("RunFast");

            fatCountdown = FAT_TIME;

            // Cancel chilli
            GetComponent<Trail>().emit = false;
            chilliCountdown = 0;
        }

        // Destrory only if not blood
        if( col.gameObject.name != "Blood(Clone)")
            GameObject.Destroy(col.gameObject);
    }

    public void dieByWolf()
    {
        GetComponent<Trail>().emit = false;
        GetComponent<Trail>().enabled = false;
        tkAni.Play("DieByWolf");
    }

    void obj_oncomplete(TweenEvent data)
    {
        GameObject.Destroy((GameObject)data.parms[0]); 
    }
}
