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

    public tk2dUIItem gameButton;

    public Flea flea;
    public Wolf wolf;

    public tk2dClippedSprite blood;
    private float bloodCount;
    private float bloodDecreseSpeed = -0.005f;

    public AudioClip[] clips;

    public void Start()
    {
        showMenu();

        gameButton.OnClick += gameButton_onclick;
        gameButton.OnDown += flea.buttonDown;
        gameButton.OnUp += flea.buttonUp;
    }

    public void showMenu()
    {
        Debug.Log("showMenu");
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

        levelman.startLevel();
    }

    void FixedUpdate()
    {
        if (!isGameOver && bloodCount >= 0 && bloodCount <= 1)
        {
            updateBlood(Time.deltaTime * bloodDecreseSpeed);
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
    }

    public void gameOver()
    {
        isGameOver = true;
        isMoving = false;

        HOTween.Kill();
    }
}
;