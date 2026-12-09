using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameBehavior : MonoBehaviour
{
    public enum GameState
    {
        StartMenu,
        Playing,
        Paused,
        GameOver,
        MissionComplete
    }

    [Header("Game State")]
    public GameState CurrentState = GameState.StartMenu;

    [Header("HUD")]
    public TextMeshProUGUI HealthText;
    public TextMeshProUGUI ItemText;
    public TextMeshProUGUI ProgressText;
    public TextMeshProUGUI AmmoText;
    public TextMeshProUGUI ScoreText;

    [Header("Game Settings")]
    public int MaxItems = 5;
    public int MaxHP = 10;

    [Header("Scoring")]
    public int EnemyKillPoints = 100;
    public int ItemPoints = 250;
    public int MissionCompletePoints = 500;

    [Header("Menus")]
    public GameObject StartMenuPanel;
    public GameObject HelpPanel;
    public GameObject PauseMenuPanel;

    [Header("End Game UI")]
    public GameObject LossButton;
    public GameObject RestartButton;
    public GameObject WinButton;

    private int _itemsCollected = 0;
    private int _playerHP = 10;
    private int _score = 0;

    public int Items
    {
        get { return _itemsCollected; }
        set
        {
            if (CurrentState != GameState.Playing)
                return;

            int previousItems = _itemsCollected;

            _itemsCollected = Mathf.Clamp(value, 0, MaxItems);

            int itemsGained = Mathf.Max(
                0, _itemsCollected - previousItems
            );

            AddScore(itemsGained * ItemPoints);

            UpdateItemText();

            if (_itemsCollected >= MaxItems)
            {
                WinGame();
            }
            else
            {
                ProgressText.text = "Energy cell found, only " +
                    (MaxItems - _itemsCollected) + " more to go!";
            }
        }
    }

    public int HP
    {
        get { return _playerHP; }
        set
        {
            if (CurrentState != GameState.Playing)
                return;

            int previousHP = _playerHP;

            _playerHP = Mathf.Clamp(value, 0, MaxHP);

            UpdateHealthText();

            if (_playerHP <= 0)
            {
                LoseGame();
            }
            else if (_playerHP < previousHP)
            {
                ProgressText.text = "You've been hurt!";
            }
            else if (_playerHP > previousHP)
            {
                ProgressText.text = "Health restored!";
            }
        }
    }

    void Start()
    {
        _playerHP = MaxHP;
        _itemsCollected = 0;
        _score = 0;

        UpdateHealthText();
        UpdateItemText();
        UpdateScoreText();

        ProgressText.text = "Recover all energy cells!";

        ChangeState(GameState.StartMenu);
    }

    void Update()
    {
        // Escape toggles between playing and paused.
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (CurrentState == GameState.Playing)
            {
                PauseGame();
            }
            else if (CurrentState == GameState.Paused)
            {
                ResumeGame();
            }
        }
    }

    // Centralised control of game states.
    public void ChangeState(GameState newState)
    {
        CurrentState = newState;

        Debug.Log("Game state: " + CurrentState);

        SetUIActive(StartMenuPanel, false);
        SetUIActive(HelpPanel, false);
        SetUIActive(PauseMenuPanel, false);

        SetUIActive(LossButton, false);
        SetUIActive(WinButton, false);
        SetUIActive(RestartButton, false);

        bool isPlaying = newState == GameState.Playing;

        Time.timeScale = isPlaying ? 1f : 0f;

        Cursor.lockState = isPlaying
            ? CursorLockMode.Locked
            : CursorLockMode.None;

        Cursor.visible = !isPlaying;

        switch (newState)
        {
            case GameState.StartMenu:
                SetUIActive(StartMenuPanel, true);
                break;

            case GameState.Playing:
                break;

            case GameState.Paused:
                SetUIActive(PauseMenuPanel, true);
                break;

            case GameState.GameOver:
                SetUIActive(LossButton, true);
                SetUIActive(RestartButton, true);
                ProgressText.text = "You lose!";
                break;

            case GameState.MissionComplete:
                SetUIActive(WinButton, true);
                SetUIActive(RestartButton, true);
                ProgressText.text = "Mission complete!";
                break;
        }
    }

    void SetUIActive(GameObject uiObject, bool active)
    {
        if (uiObject != null)
        {
            uiObject.SetActive(active);
        }
    }

    void UpdateHealthText()
    {
        HealthText.text = "Health: " +
            _playerHP + " / " + MaxHP;
    }

    void UpdateItemText()
    {
        ItemText.text = "Energy Cells: " +
            _itemsCollected + " / " + MaxItems;
    }

    void UpdateScoreText()
    {
        if (ScoreText != null)
        {
            ScoreText.text = "Score: " + _score;
        }
    }

    // Awards points and updates the HUD.
    public void AddScore(int points)
    {
        if (CurrentState != GameState.Playing)
            return;

        _score += points;

        UpdateScoreText();

        Debug.Log("Score: " + _score);
    }

    public void UpdateAmmo(int currentAmmo, int reserveAmmo)
    {
        if (AmmoText != null)
        {
            AmmoText.text = "Ammo: " +
                currentAmmo + " / " + reserveAmmo;
        }
    }

    public void StartGame()
    {
        ChangeState(GameState.Playing);
    }

    public void PauseGame()
    {
        ChangeState(GameState.Paused);
    }

    public void ResumeGame()
    {
        ChangeState(GameState.Playing);
    }

    public void ShowHelp()
    {
        SetUIActive(StartMenuPanel, false);
        SetUIActive(HelpPanel, true);
    }

    public void CloseHelp()
    {
        SetUIActive(HelpPanel, false);
        SetUIActive(StartMenuPanel, true);
    }

    public void WinGame()
    {
        if (CurrentState != GameState.Playing)
            return;

        AddScore(MissionCompletePoints);

        ChangeState(GameState.MissionComplete);
    }

    public void LoseGame()
    {
        ChangeState(GameState.GameOver);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}