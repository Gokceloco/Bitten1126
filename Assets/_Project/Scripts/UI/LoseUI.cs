using UnityEngine;

public class LoseUI : MonoBehaviour
{
    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Show()
    {
        Invoke(nameof(SetActiveTrue), 1);
    }

    void SetActiveTrue()
    {
        gameObject.SetActive(true);
    }

    public void LoseButtonPressed()
    {
        Hide();
        GameDirector.instance.RestartLevel();
    }
}
