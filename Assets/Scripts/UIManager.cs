using System.Collections;
using TMPro;
using UnityEngine;

    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance; 

        [Header("UI Elements")]
        public TextMeshProUGUI countText;
        public GameObject winBoard;      
        public GameObject defeatPanel;   
        public GameObject pausePanel;    

        private bool isPaused = false;

        void Awake()
        {
            if (Instance == null) 
            {
                Instance = this;
            }
            else 
            {
                Destroy(gameObject); 
            }
        }

        void Start()
        {
            if (winBoard != null) winBoard.SetActive(false);
            if (defeatPanel != null) defeatPanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
        }
        

        public void UpdateScore(int count)
        {
            if (countText != null) countText.text = "Count: " + count.ToString();
        }

        public void ShowWin()
        {
            if (winBoard != null) winBoard.SetActive(true);
            StartCoroutine(HideWinBoardRoutine());
        }

        private IEnumerator HideWinBoardRoutine()
        {
            yield return new WaitForSeconds(5f); 
            if (winBoard != null) winBoard.SetActive(false); 
        }

        public void ShowDefeat()
        {
            if (defeatPanel != null) defeatPanel.SetActive(true);
        }
        

        public void TogglePause()
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }

        private void PauseGame()
        {
            if (pausePanel != null) pausePanel.SetActive(true);
            Time.timeScale = 0f;
            isPaused = true;
        }

        private void ResumeGame()
        {
            if (pausePanel != null) pausePanel.SetActive(false);
            Time.timeScale = 1f;
            isPaused = false;
        }

        public bool IsPaused()
        {
            return isPaused;
        }
    }
