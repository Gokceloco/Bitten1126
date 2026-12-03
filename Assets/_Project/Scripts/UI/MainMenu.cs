using DG.Tweening;
using System;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public RectTransform bg;
    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true);

        bg.anchoredPosition = new Vector2(0,-290);
        bg.DOAnchorPosY(300, 100);
    }

    public void StartButtonPressed()
    {
        Hide();
        GameDirector.instance.RestartLevel();
    }
}
