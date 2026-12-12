using UnityEngine;
using UnityEngine.UI;

public class CanvasManager : MonoBehaviour
{
    private enum MenuType
    {
        PauseMenu,
        None
    }

    [Header("UI Elements")]
    [SerializeField] private Button quitButton;
    [SerializeField] private Button resumeButton;

    [Header("Menu References")]
    [SerializeField] private GameObject pauseMenu;

    void Start()
    {
        if (quitButton)
            quitButton.onClick.AddListener(QuitButtonClicked);
        if (resumeButton)
            resumeButton.onClick.AddListener(() => SetMenu(MenuType.None));

        SetMenu(MenuType.None);
    }

    void Update()
    {
        if (!pauseMenu) return;

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (pauseMenu.activeSelf)
            {
                SetMenu(MenuType.None);
            }
            else
            {
                SetMenu(MenuType.PauseMenu);
            }
        }
    }

    void QuitButtonClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDestroy()
    {
        if (quitButton)
            quitButton.onClick.RemoveAllListeners();
        if (resumeButton)
            resumeButton.onClick.RemoveAllListeners();
    }

    void SetMenu(MenuType type)
    {
        if (pauseMenu) pauseMenu.SetActive(type == MenuType.PauseMenu);

        if (type == MenuType.PauseMenu)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }
    }
}