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

    public tk2dTextMesh scoreTxt;
    private int scoreVal;

    public tk2dUIItem gameButton;

    public Flea flea;
    public Wolf wolf;

    public tk2dClippedSprite blood;
    private float bloodCount;
    public float bloodDecreseSpeed = -0.005f;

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
        screenMenu.showMenu();
        flea.reset();
        wolf.reset();

        bloodCount = 0;
        updateBlood(0);

        levelman.resetBg();
    }

    public void newGame()
    {
        isGameOver = false;
        wolf.reset();
        //wolf.advance();

        scoreVal = 0;
        scoreTxt.text = "0";

        levelman.startLevel();
    }

    void FixedUpdate()
    {
        if (!isGameOver && bloodCount >= 0 && bloodCount <= 1)
        {
            updateBlood(Time.deltaTime * bloodDecreseSpeed);
        }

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
        if (isGameOver)
        {
            showMenu();
        }
    }

    public void updateBlood(float amount)
    {
        bloodCount += amount;
        if (bloodCount >= 1)
        {
            playClip(6);    // Score sound
            scoreVal++;
            bloodCount = 0;
            scoreTxt.text = scoreVal.ToString();
            levelman.nextLevel();
        }
        else if( amount > 0)
        {
            playClip(2);   // Blood-collect sound
        }
        blood.clipTopRight = new Vector2(1, bloodCount);
    }

    public void playClip(int iClip)
    {
        if (iClip < clips.Length)
        {
            this.audio.PlayOneShot(clips[iClip]);
        }
    }

    public void wolfCaughtFlea()
    {
        gameOver();
        flea.dieByWolf();
        wolf.GetComponent<tk2dSpriteAnimator>().Play("Eating");
        playClip(10);
    }

    public void gameOver()
    {
        isGameOver = true;
        isMoving = false;

        screenGameOver.gameObject.SetActive(true);
        screenGameOver.setScore(scoreVal);

        HOTween.Kill();
    }
}
