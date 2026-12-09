using UnityEngine;
using UnityEngine.UI;

public class PauseMenuScript : MonoBehaviour
{
    [SerializeField]
    private Button PauseButton;

    [SerializeField]
    private Button ContinueButton;
    [SerializeField]
    private Button QuitButton;
    [SerializeField]
    private Button MainMenuButton;
    [SerializeField]
    private Button MainMenuInvisibleBtn;

    [SerializeField]
    private GameObject PauseMenu;
    [SerializeField]
    private GameObject MainMenu;
    

private void Awake()
{
    PauseButton.onClick.AddListener(Pause);
    ContinueButton.onClick.AddListener(Resume);
    QuitButton.onClick.AddListener(Quit);
    MainMenuButton.onClick.AddListener(OpenMenu);
    MainMenuInvisibleBtn.onClick.AddListener(CloseMenu);
}

    private void Pause()
    {
        Time.timeScale = 0f;
        PauseMenu.SetActive(true);
    }

    private void Resume()
    {
        Time.timeScale = 1f;
        PauseMenu.SetActive(false);
    }
    private void Quit()
    {
        Application.Quit();
    }
    private void OpenMenu()
    {
        Time.timeScale = 1f;
        PauseMenu.SetActive(false);
        MainMenu.SetActive(true);
    }
    private void CloseMenu()
    {
        MainMenu.SetActive(false);
    }
}