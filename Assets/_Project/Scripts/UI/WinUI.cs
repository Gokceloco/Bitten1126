using DG.Tweening;
using UnityEngine;

public class WinUI : MonoBehaviour
{
    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Show()
    {
        Invoke(nameof(SetActiveTrue), 3);
    }

    void SetActiveTrue()
    {
        gameObject.SetActive(true);
    }

    public void WinButtonPressed()
    {
        Hide();
        GameDirector.instance.LoadNextLevel();
    }
}
