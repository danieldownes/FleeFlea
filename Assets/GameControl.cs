using UnityEngine;
using System.Collections;
using Holoville.HOTween;

public class GameControl : MonoBehaviour
{
    public bool isMoving;
    public bool isGameOver;

    public Menu screenMenu;
    public GameOverScreen screenGameOver;

    public LevelManager levelman;

    public AppleAd appleAd;

    public Bank bloodBank;

    public tk2dUIItem gameButton;
    private bool canClick;

    public tk2dUIItem btnQuit;

    public Flea flea;
    public Wolf wolf;

    public AudioClip[] clips;

    private float wolfNearSndTime;
    private float wolfNearSndTimeDur = 4f;

    public void Start()
    {
        showMenu();

        gameButton.OnClick += gameButton_onclick;
        gameButton.OnDown += flea.buttonDown;
        gameButton.OnUp += flea.buttonUp;
    }

    public void showMenu()
    {
        screenGameOver.gameObject.SetActive(false);
        isMoving = true;
        isGameOver = true;
        canClick = true;
        screenMenu.showMenu();
        flea.reset();
        wolf.reset();
        levelman.resetBg();
        bloodBank.reset();

        btnQuit.gameObject.SetActive(false);

        appleAd.hideBanner();
    }

    public void newGame()
    {
        isGameOver = false;
        wolf.reset();
        //wolf.advance();

        bloodBank.reset();

        levelman.startLevel();

        btnQuit.gameObject.SetActive(true);
    }

    void FixedUpdate()
    {
        // Check if wolf near (and play sound if he is)
        if (wolf.transform.position.x > -1f && !isGameOver)
        {
            wolfNearSndTime -= Time.deltaTime;
            if (wolfNearSndTime < 0)
            {
                playClip(5);
                wolfNearSndTime = wolfNearSndTimeDur;
            }
        }
    }

    private void gameButton_onclick()
    {
        if (isGameOver && canClick && !isMoving)
        {
            showMenu();
        }
    }

    public void playClip(int iClip)
    {
        if (iClip < clips.Length)
            this.GetComponent<AudioSource>().PlayOneShot(clips[iClip]);
    }

    public void wolfCaughtFlea()
    {
        gameOver();
        flea.dieByWolf();
        wolf.GetComponent<tk2dSpriteAnimator>().Play("Eating");
        playClip(10);
    }

    private void btnQuit_onclick()
    {
        gameOver();

        screenMenu.hideTap();
        flea.dieByWolf();

        wolf.offscreen();
    }


    public void gameOver()
    {
        isGameOver = true;
        isMoving = false;

        Time.timeScale = 1f;
        
        HOTween.Kill();

        screenGameOver.gameObject.SetActive(true);
        screenGameOver.setScore(bloodBank.scoreVal);
        canClick = false;

        btnQuit.gameObject.SetActive(false);
        
        // Tween GameOver screen in
        screenGameOver.transform.position = Vector3.up * 3;
        TweenParms parms = new TweenParms();
        parms = new TweenParms();
        parms.Prop("position", Vector3.up * -0.31f);
        parms.Ease(EaseType.EaseOutBounce);
        parms.OnComplete(screenGameOver_oncomplete);
        HOTween.To(screenGameOver.transform, 2.5f, parms);
    }

    void screenGameOver_oncomplete()
    {
        canClick = true;
        if (screenGameOver.setScore(bloodBank.scoreVal))
            playClip(11);           // Play New best score snd
        else
            appleAd.showBanner();
    }
}
