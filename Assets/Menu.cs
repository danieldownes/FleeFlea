using UnityEngine;
using System.Collections;
using Holoville.HOTween;

public class Menu : MonoBehaviour
{
    public GameControl game;

    public tk2dSprite logoFlee;
    public tk2dSprite logoFlea;

    public tk2dUIItem btnPlay;
    public tk2dUIItem btnLeader;

    public tk2dSprite ready;

    public tk2dSprite tap;

    public Transform hud;

    Tweener tapTween1;
    Tweener tapTween2;

    void Start()
    {
        // If widescreen, then move some UI items
        if (Camera.main.aspect >= 1.7)
        {
            hud.Translate(-1f, 0, 0);
            btnLeader.transform.Translate(1f, 0, 0);
        }
    }

    void OnEnable()
    {
        btnPlay.OnClick += btnPlay_click;
        btnLeader.OnClick += btnLeader_click;
        
        tap.color = new Color(1, 1, 1, 0);
    }

    void DisableMe()
    {
        btnPlay.OnClick -= btnPlay_click;
        btnLeader.OnClick -= btnLeader_click;
    }

    public void showMenu()
    {
        transform.position = Vector3.zero;
        ready.transform.position = new Vector3(4, 0.35f, -1f);
    }

    void btnPlay_click()
    {
        Debug.Log("play");
        game.newGame();

        // Tween off menu items
        moveoff(ready.transform, 12f, false);
        moveoff(this.transform, 25f, true);

        showTap();
    }

    void btnLeader_click()
    {
        SocialHelper.ShowLeaderboard();
    }


    /*
    void twichingLogo(Transform obj, float delay)
    {
        TweenParms parms = new TweenParms();
        parms = new TweenParms();
        parms.Prop("position", new Vector3(obj.position.x - 5f, obj.position.y, obj.position.z));
        parms.Delay(delay);
        parms.Ease(EaseType.EaseInOutBounce);
        //parms.OnComplete(moveoff_oncomplete, obj, delay);
        HOTween.To(obj, 3.5f, parms);
    }
    */

    void moveoff(Transform obj, float x_amount,  bool processComplete)
    {
        TweenParms parms = new TweenParms();
        parms = new TweenParms();
        parms.Prop("position", new Vector3(obj.position.x - x_amount, obj.position.y, obj.position.z));
        parms.Ease(EaseType.Linear);
        if( processComplete)
            parms.OnComplete(moveoff_oncomplete);

        HOTween.To(obj, 3.1f, parms);
    }

    void moveoff_oncomplete()
    {
    }

    void showTap()
    {
        tap.transform.position = Vector3.up * -0.32f;
        
        TweenParms parms = new TweenParms();
        parms.Prop("position", Vector3.up * -0.53f);
        parms.Delay(2);
        tapTween1 = HOTween.To(tap.transform, 0.5f, parms);
        
        parms = new TweenParms();
        parms.Prop("color", new Color(1, 1, 1, 1));
        parms.Delay(2);
        tapTween2 = HOTween.To(tap, 0.5f, parms);
        
    }

    public void hideTap()
    {
        tapTween1.Kill();
        tapTween2.Kill();

        TweenParms parms = new TweenParms();
        parms.Prop("position", Vector3.up * -0.73f);
        HOTween.To(tap.transform, 0.5f, parms);

        parms = new TweenParms();
        parms.Prop("color", new Color(1, 1, 1, 0));
        HOTween.To(tap, 0.5f, parms);
    }
	
}
