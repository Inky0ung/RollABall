using UnityEngine;
using UnityEngine.SceneManagement;

namespace Menu
{
    public class MenuManager : MonoBehaviour
    {
        public GameObject mainPanel;
        public GameObject settingsPanel;
        public GameObject audioPanel;
        public GameObject graphicsPanel;

        public void StartGame()
        {
            SceneManager.LoadScene("Minigame");
        }
        
        public void SettingsOpen()
        {
            settingsPanel.SetActive(true);
            mainPanel.SetActive(false);
        }

        public void SettingsClose()
        {
            settingsPanel.SetActive(false);
            audioPanel.SetActive(false);
            graphicsPanel.SetActive(false);
            mainPanel.SetActive(true);
        }

        public void OpenAudioPanel()
        {
            audioPanel.SetActive(true);
            graphicsPanel.SetActive(false);
        }

        public void OpenGraphicsPanel()
        {
            graphicsPanel.SetActive(true);
            audioPanel.SetActive(false);
        }

        public void ExitGame()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
