using UnityEngine;
using System.Collections;
using Holoville.HOTween;

public class Bank : MonoBehaviour
{
    public GameControl _game;

    public tk2dClippedSprite blood;

    private float bloodCount;
    public float bloodDecreseSpeed;

    public tk2dTextMesh scoreTxt;
    public int scoreVal;

    private bool justScored;    // true when animation in progress


    public void reset()
    {
        justScored = false;
        bloodCount = 0;
        updateBlood(0, false);
        scoreVal = 0;
        scoreTxt.text = "0";
    }

    void FixedUpdate()
    {
        if (!_game.isGameOver && bloodCount >= 0f && bloodCount < 1f && !justScored)
        {
            updateBlood(Time.deltaTime * bloodDecreseSpeed, false);
        }
    }

    public void updateBlood(float amount, bool doTween)
    {
        if( amount > 0)
            _game.playClip(2);   // Blood-collect sound

        bloodCount += amount;
        if (bloodCount >= 1f)
        {
            scoreVal++;
            bloodCount = 0;
            _game.levelman.nextLevel();
            justScored = true;
        }

        // Update UI
        if (doTween)
        {
            TweenParms parms = new TweenParms();
            parms = new TweenParms();
            parms.Prop("clipTopRight", new Vector2(1, justScored?1:bloodCount));
            parms.Ease(EaseType.EaseInOutSine);
            if( justScored)
                parms.OnComplete(bloodScoreAni_oncomplete);
            else
                parms.OnComplete(bloodAni_oncomplete);
            HOTween.To(blood, 0.7f, parms);

            justScored = true;  // Block updating of blood decreasing while tween is active
        }
        else
            blood.clipTopRight = new Vector2(1, bloodCount);

    }

    private void bloodAni_oncomplete()
    {
        justScored = false;
    }

    private void bloodScoreAni_oncomplete()
    {
        justScored = false;
        updateBlood(0, false);
        _game.playClip(6);    // Score sound
        scoreTxt.text = scoreVal.ToString();

        // Enlarge blood bank animation
        transform.localScale = Vector3.one * 1.5f;
        TweenParms parms = new TweenParms();
        parms = new TweenParms();
        parms.Prop("localScale", Vector3.one);
        parms.Ease(EaseType.EaseInSine);
        HOTween.To(transform, 0.5f, parms);
    }

}
