using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameDirector gameDirector;
    private MainMenu _mainMenu;
    public WinUI winUI;
    public LoseUI loseUI;

    private void Start()
    {
        _mainMenu = GetComponentInChildren<MainMenu>();
    }

    public void ShowMainMenu()
    {
        _mainMenu.Show();
        winUI.Hide();
        loseUI.Hide();
    }

    public void HideMainMenu() 
    {
        _mainMenu.Hide();
    }

    public void ShowWinUI()
    {
        winUI.Show();
    }
    public void ShowLoseUI()
    {
        loseUI.Show();
    }
}
