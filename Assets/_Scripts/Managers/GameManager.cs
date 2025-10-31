using UnityEngine;
using System;
using System.Collections;

public class GameManager : MonoBehaviour, IDamageable
{
    public static GameManager Instance { get; private set; }

    #region Events
    public event Action<int> OnScoreChanged;
    public event Action<int, int> OnHealthChanged;
    public event Action<int, int> OnAmmoChanged;
    public event Action<string> OnWeaponChanged;
    public event Action OnGamePaused;
    public event Action OnGameResumed;
    public event Action OnGameOver;
    public event Action OnLevelComplete;
    #endregion

    #region Game State
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver,
        LevelComplete
    }

    [Header("Game State")]
    [SerializeField] private GameState currentState = GameState.MainMenu;
    public GameState CurrentState => currentState;
    #endregion

    #region Player Stats
    [Header("Player Stats")]
    [SerializeField] private int maxHealth = 175;
    [SerializeField] private int currentHealth = 175;
    [SerializeField] private int currentScore = 0;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public int CurrentScore => currentScore;
    #endregion

    #region Weapon Stats
    [Header("Weapon")]
    [SerializeField] private string currentWeaponName = "Pulse Pistols";
    [SerializeField] private int currentAmmo = 40;
    [SerializeField] private int reserveAmmo = 120;

    public string CurrentWeaponName => currentWeaponName;
    public int CurrentAmmo => currentAmmo;
    public int ReserveAmmo => reserveAmmo;
    #endregion

    #region Level Info
    [Header("Level Info")]
    [SerializeField] private string currentLevelName = "";
    [SerializeField] private int enemiesKilled = 0;
    [SerializeField] private int totalEnemies = 0;

    public string CurrentLevelName => currentLevelName;
    public int EnemiesKilled => enemiesKilled;
    public int TotalEnemies => totalEnemies;
    #endregion

    #region Music
    [Header("Music")]
    [SerializeField] private AudioClip gameplayMusic;
    [SerializeField] private bool playMusicOnStart = true;
    private bool musicStarted = false;
    #endregion

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("GameManager initialized - Tracer HP: 175");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (playMusicOnStart && gameplayMusic != null)
        {
            StartCoroutine(StartMusicWhenReady());
        }
    }

    private IEnumerator StartMusicWhenReady()
    {
        int maxAttempts = 100;
        int attempts = 0;

        while (AudioManager.Instance == null && attempts < maxAttempts)
        {
            attempts++;
            yield return new WaitForSeconds(0.1f);
        }

        if (AudioManager.Instance != null && !musicStarted)
        {
            AudioManager.Instance.PlayMusic(gameplayMusic);
            musicStarted = true;
            Debug.Log("Gameplay music started!");
        }
        else
        {
            Debug.LogWarning("AudioManager not found after waiting! Make sure AudioManager exists in the scene.");
        }
    }

    public void PlayGameplayMusic()
    {
        if (gameplayMusic != null && AudioManager.Instance != null && !musicStarted)
        {
            AudioManager.Instance.PlayMusic(gameplayMusic);
            musicStarted = true;
            Debug.Log("Gameplay music started manually!");
        }
    }

    private void OnDestroy()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();
            musicStarted = false;
        }
    }

    #region IDamageable Implementation

    public void TakeDamage(int damage)
    {
        SetHealth(currentHealth - damage);
        Debug.Log($"Player took {damage} damage. Health: {currentHealth}/{maxHealth}");
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }

    public bool IsDead()
    {
        return currentHealth <= 0;
    }

    #endregion

    #region Game State Management

    public void SetGameState(GameState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;

        switch (newState)
        {
            case GameState.Playing:
                Time.timeScale = 1f;
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;

                if (playMusicOnStart && !musicStarted)
                {
                    PlayGameplayMusic();
                }
                break;

            case GameState.Paused:
                Time.timeScale = 0f;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                OnGamePaused?.Invoke();
                break;

            case GameState.MainMenu:
                Time.timeScale = 1f;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                break;

            case GameState.GameOver:
                Time.timeScale = 0f;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                OnGameOver?.Invoke();
                break;

            case GameState.LevelComplete:
                Time.timeScale = 0f;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                OnLevelComplete?.Invoke();
                SaveLevelProgress();
                break;
        }

        Debug.Log($"GameState changed to: {newState}");
    }

    public void PauseGame()
    {
        if (currentState == GameState.Playing)
        {
            SetGameState(GameState.Paused);
        }
    }

    public void ResumeGame()
    {
        if (currentState == GameState.Paused)
        {
            SetGameState(GameState.Playing);
            OnGameResumed?.Invoke();
        }
    }

    public void TogglePause()
    {
        if (currentState == GameState.Playing)
            PauseGame();
        else if (currentState == GameState.Paused)
            ResumeGame();
    }

    #endregion

    #region Player Health

    public void SetHealth(int health)
    {
        currentHealth = Mathf.Clamp(health, 0, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            PlayerDied();
        }
    }

    public void Heal(int amount)
    {
        SetHealth(currentHealth + amount);
        Debug.Log($"Player healed {amount}. Health: {currentHealth}/{maxHealth}");
    }

    private void PlayerDied()
    {
        Debug.Log("Player died!");
        SetGameState(GameState.GameOver);
    }

    #endregion

    #region Score

    public void AddScore(int points)
    {
        currentScore += points;
        OnScoreChanged?.Invoke(currentScore);
        Debug.Log($"Score: {currentScore} (+{points})");
    }

    public void ResetScore()
    {
        currentScore = 0;
        OnScoreChanged?.Invoke(currentScore);
    }

    #endregion

    #region Weapon Management

    public void SetWeapon(string weaponName, int ammo, int reserve)
    {
        currentWeaponName = weaponName;
        currentAmmo = ammo;
        reserveAmmo = reserve;
        OnWeaponChanged?.Invoke(weaponName);
        OnAmmoChanged?.Invoke(currentAmmo, reserveAmmo);
        Debug.Log($"Weapon changed to: {weaponName}");
    }

    public void SetAmmo(int ammo, int reserve)
    {
        currentAmmo = Mathf.Max(0, ammo);
        reserveAmmo = Mathf.Max(0, reserve);
        OnAmmoChanged?.Invoke(currentAmmo, reserveAmmo);
    }

    public void UseAmmo(int amount)
    {
        currentAmmo = Mathf.Max(0, currentAmmo - amount);
        OnAmmoChanged?.Invoke(currentAmmo, reserveAmmo);
    }

    public void Reload()
    {
        if (reserveAmmo > 0)
        {
            int ammoNeeded = 40 - currentAmmo;
            int ammoToReload = Mathf.Min(ammoNeeded, reserveAmmo);

            currentAmmo += ammoToReload;
            reserveAmmo -= ammoToReload;

            OnAmmoChanged?.Invoke(currentAmmo, reserveAmmo);
            Debug.Log($"Reloaded: {currentAmmo}/{reserveAmmo}");
        }
    }

    public void AddAmmo(int amount)
    {
        reserveAmmo += amount;
        OnAmmoChanged?.Invoke(currentAmmo, reserveAmmo);
    }

    #endregion

    #region Enemy Management

    public void RegisterEnemy()
    {
        totalEnemies++;
    }

    public void EnemyKilled(int scoreValue)
    {
        enemiesKilled++;
        AddScore(scoreValue);
        Debug.Log($"Enemy killed: {enemiesKilled}/{totalEnemies}");

        if (enemiesKilled >= totalEnemies && totalEnemies > 0)
        {
            LevelCompleted();
        }
    }

    #endregion

    #region Level Management

    public void StartLevel(string levelName)
    {
        currentLevelName = levelName;
        enemiesKilled = 0;
        totalEnemies = 0;
        ResetScore();
        SetHealth(maxHealth);
        SetGameState(GameState.Playing);
        Debug.Log($"Level started: {levelName}");
    }

    private void LevelCompleted()
    {
        Debug.Log("Level completed!");
        SetGameState(GameState.LevelComplete);
    }

    private void SaveLevelProgress()
    {
        if (PlayerPreferences.Instance != null)
        {
            PlayerPreferences.Instance.SetHighScore(currentScore);
            PlayerPreferences.Instance.SetLastPlayedLevel(currentLevelName);
        }
    }

    #endregion

    #region Reset

    public void ResetGame()
    {
        currentHealth = maxHealth;
        currentScore = 0;
        enemiesKilled = 0;
        totalEnemies = 0;
        currentAmmo = 40;
        reserveAmmo = 120;
        currentWeaponName = "Pulse Pistols";

        Debug.Log("Game reset");
    }

    #endregion
}