using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public GameObject mainMenuPanel;

    public void Play()
    {
        mainMenuPanel.SetActive(false);
        SceneManager.LoadScene("Gameplay_World");
    }
}
namespace HeroTrust.Systems
{
    public class MainMenuUI : MonoBehaviour
    {
        [Header("Panels")]
        public GameObject mainMenuPanel;
        public GameObject settingsPanel;

        [Header("Disable while in menu")]
        public MonoBehaviour[] disableWhileMenu;

        [Header("Scenes")]
        public string gameplaySceneName = "Gameplay_World"; // имя сцены игры

        void Start()
        {
            ShowMain();
        }

        public void ShowMain()
        {
            if (mainMenuPanel) mainMenuPanel.SetActive(true);
            if (settingsPanel) settingsPanel.SetActive(false);
            EnterMenuMode();
        }

        public void ShowSettings()
        {
            if (settingsPanel) settingsPanel.SetActive(true);
            if (mainMenuPanel) mainMenuPanel.SetActive(false);
            EnterMenuMode();
        }

        public void Play()
        {
            ExitMenuMode();
            SceneManager.LoadScene(gameplaySceneName);
        }

        public void Quit()
        {
            Application.Quit();
        }

        void EnterMenuMode()
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            if (disableWhileMenu != null)
                foreach (var c in disableWhileMenu) if (c) c.enabled = false;
        }

        void ExitMenuMode()
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;

            if (disableWhileMenu != null)
                foreach (var c in disableWhileMenu) if (c) c.enabled = true;
        }
    }
}