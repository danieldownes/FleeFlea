using UnityEngine;
using System.Collections;

public class GameControl : MonoBehaviour
{
    public tk2dClippedSprite blood;
    private float bloodCount;

    void FixedUpdate()
    {
        if (bloodCount >= 0 && bloodCount <= 1)
        {
            updateBlood(-0.0005f); //TODO: Use Time
        }

    }

    public void updateBlood(float amount)
    {
        bloodCount += amount;
        blood.clipTopRight = new Vector2(1, bloodCount);
    }
}
