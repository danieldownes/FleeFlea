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

    public Flea flea;
    public Wolf wolf;

    public tk2dClippedSprite blood;
    private float bloodCount;
    private float bloodDecreseSpeed = -0.005f;

    public AudioClip[] clips;

    public void Start()
    {
        showMenu();
    }

    public void showMenu()
    {
        isMoving = true;
        isGameOver = true;
        //flea.reset();
        wolf.reset();
    }

    public void newGame()
    {
        isGameOver = false;
        wolf.reset();
        wolf.advance();

        levelman.startLevel();
    }

    void FixedUpdate()
    {
        if (bloodCount >= 0 && bloodCount <= 1)
        {
            updateBlood(Time.deltaTime * bloodDecreseSpeed); //TODO: Use Time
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

    public void gameOver()
    {
        isGameOver = true;
        isMoving = false;

        HOTween.Kill();
    }
}
