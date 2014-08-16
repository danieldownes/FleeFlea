using UnityEngine;
using System.Collections;
using Holoville.HOTween;

public class Menu : MonoBehaviour
{
    public GameControl game;

    public tk2dSprite logoFlee;
    public tk2dSprite logoFlea;

    public tk2dUIItem btnPlay;

    public tk2dSprite ready;

    void OnEnable()
    {
        btnPlay.OnClick += btnPlay_click;
    }

    void DisableMe()
    {
        btnPlay.OnClick -= btnPlay_click;
    }

    public void showMenu()
    {
        transform.position = Vector3.zero;
        ready.transform.position = new Vector3(4, 1, -1f);
    }

    void btnPlay_click()
    {
        Debug.Log("play");
        game.newGame();

        // Tween off menu items
        moveoff(ready.transform, 10f, false);
        moveoff(this.transform, 25f, true);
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

        HOTween.To(obj, 3.5f, parms);
    }

    void moveoff_oncomplete()
    {
    }
	
}
