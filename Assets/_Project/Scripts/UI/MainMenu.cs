using System;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void StartButtonPressed()
    {
        Hide();
        GameDirector.instance.RestartLevel();
    }
}
