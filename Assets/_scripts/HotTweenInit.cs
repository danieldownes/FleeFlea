using UnityEngine;
using System.Collections;
using Holoville.HOTween;
using Holoville.HOTween.Plugins;

public class HotTweenInit : MonoBehaviour
{
	void Start()
	{
		HOTween.Init(true, true, true);
		HOTween.EnableOverwriteManager();
	}
}
