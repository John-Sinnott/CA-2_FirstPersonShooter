using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameBehavior : MonoBehaviour
{
    // All possible game states.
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

    [Header("Game Settings")]
    public int MaxItems = 5;
    public int MaxHP = 10;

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

    private string _ItemBaseText;
    private string _HealthBaseText;

    public int Items
    {
        get { return _itemsCollected; }
        set
        {
            if (CurrentState != GameState.Playing)
                return;

            _itemsCollected = value;

            UpdateText(ItemText, _ItemBaseText, Items);

            if (_itemsCollected >= MaxItems)
            {
                WinGame();
            }
            else
            {
                ProgressText.text = "Item found, only " +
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

            UpdateText(HealthText, _HealthBaseText, HP);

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

        _ItemBaseText = ItemText.text;
        UpdateText(ItemText, _ItemBaseText, Items);

        _HealthBaseText = HealthText.text;
        UpdateText(HealthText, _HealthBaseText, HP);

        Character hero = new Character();
        hero.name = "Aria";

        Debug.LogFormat("Hero: {0} - {1} EXP",
            hero.name, hero.exp);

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

        // Hide all menus before displaying the correct one.
        SetUIActive(StartMenuPanel, false);
        SetUIActive(HelpPanel, false);
        SetUIActive(PauseMenuPanel, false);

        SetUIActive(LossButton, false);
        SetUIActive(WinButton, false);
        SetUIActive(RestartButton, false);

        bool isPlaying = newState == GameState.Playing;

        // Control time and cursor centrally.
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
                ProgressText.text = "You've found all the items!";
                break;
        }
    }

    // Safely enables or disables UI objects.
    void SetUIActive(GameObject uiObject, bool active)
    {
        if (uiObject != null)
        {
            uiObject.SetActive(active);
        }
    }

    void UpdateText(TextMeshProUGUI whichText,
        string baseText, int value)
    {
        whichText.text = baseText + value;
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