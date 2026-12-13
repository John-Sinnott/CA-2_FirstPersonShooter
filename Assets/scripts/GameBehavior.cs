using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameBehavior : MonoBehaviour
{
    // Defines the five possible states of the game.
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
    public GameObject LossPanel;
    public GameObject WinPanel;
    public GameObject Crosshair;

    private int _itemsCollected = 0;
    private int _playerHP = 10;
    private int _score = 0;

    // Handles energy cell collection, scoring and mission progression.
    public int Items
    {
        get { return _itemsCollected; }
        set
        {
            if (CurrentState != GameState.Playing)
                return;

            int previousItems = _itemsCollected;

            // Prevent the item count from exceeding the mission objective.
            _itemsCollected = Mathf.Clamp(value, 0, MaxItems);

            // Calculate how many new items were collected so points
            // are only awarded for newly collected energy cells.
            int itemsGained = Mathf.Max(
                0, _itemsCollected - previousItems
            );

            AddScore(itemsGained * ItemPoints);

            UpdateItemText();

            // Complete the mission once all energy cells are collected.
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

    // Manages player health, damage, healing and death.
    public int HP
    {
        get { return _playerHP; }
        set
        {
            if (CurrentState != GameState.Playing)
                return;

            int previousHP = _playerHP;

            // Keep health between zero and the maximum allowed HP.
            _playerHP = Mathf.Clamp(value, 0, MaxHP);

            UpdateHealthText();

            // Compare the current and previous health values
            // to determine whether the player was damaged or healed.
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
        // Initialise the player's stats and HUD before opening the main menu.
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

    // Centralises game state management so menus, gameplay
    // and cursor behaviour are controlled from one method.
    void ChangeState(GameState newState)
    {
        CurrentState = newState;

        Debug.Log("Game state: " + CurrentState);

        // Hide all panels before displaying the appropriate one.
        SetUIActive(StartMenuPanel, false);
        SetUIActive(HelpPanel, false);
        SetUIActive(PauseMenuPanel, false);
        SetUIActive(LossPanel, false);
        SetUIActive(WinPanel, false);
        SetUIActive(Crosshair, false);

        // Only allow gameplay and lock the cursor while playing.
        bool isPlaying = CurrentState == GameState.Playing;

        Time.timeScale = isPlaying ? 1f : 0f;

        Cursor.lockState = isPlaying
            ? CursorLockMode.Locked
            : CursorLockMode.None;

        Cursor.visible = !isPlaying;

        switch (CurrentState)
        {
            case GameState.StartMenu:
                SetUIActive(StartMenuPanel, true);
                break;

            case GameState.Playing:
                SetUIActive(Crosshair, true);
                break;

            case GameState.Paused:
                SetUIActive(PauseMenuPanel, true);
                break;

            case GameState.GameOver:
                SetUIActive(LossPanel, true);

                ProgressText.text = "Game Over!";
                break;

            case GameState.MissionComplete:
                SetUIActive(WinPanel, true);

                ProgressText.text = "Mission Complete!";
                break;
        }
    }

    // Check that a UI object has been assigned before changing
    // its visibility to avoid null reference errors.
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

    // Awards points during active gameplay and updates the HUD.
    public void AddScore(int points)
    {
        if (CurrentState != GameState.Playing)
            return;

        _score += points;

        UpdateScoreText();

        Debug.Log("Score: " + _score);
    }

    // Displays the remaining magazine ammunition with
    // an infinity symbol to represent unlimited reserve ammo.
    public void UpdateAmmo(int currentAmmo, int reserveAmmo)
    {
        if (AmmoText != null)
        {
            AmmoText.text = "Ammo: " +
                currentAmmo + " / ∞";
        }
    }

    // Methods connected to the menu buttons.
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

        // Award the mission completion bonus before ending gameplay.
        AddScore(MissionCompletePoints);

        ChangeState(GameState.MissionComplete);
    }

    public void LoseGame()
    {
        ChangeState(GameState.GameOver);
    }

    // Restore the time scale and reload the current scene
    // to reset the level, enemies and player statistics.
    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");

        // Stop Play Mode in the Unity Editor or close
        // the application when running a standalone build.
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}