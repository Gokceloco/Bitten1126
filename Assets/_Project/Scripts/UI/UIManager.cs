using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameDirector gameDirector;
    private MainMenu _mainMenu;

    private void Start()
    {
        _mainMenu = GetComponentInChildren<MainMenu>();
    }

    public void ShowMainMenu()
    {
        _mainMenu.Show();
    }

    public void HideMainMenu() 
    {
        _mainMenu.Hide();
    }


}
